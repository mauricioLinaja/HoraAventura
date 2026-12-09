
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    public readonly struct QuestObjectiveProgress
    {
        public string Description { get; }
        public int Current { get; }
        public int Required { get; }
        public Vector3? Position { get; }

        internal QuestObjectiveProgress(string description, int current, int required, Vector3? position)
        {
            Description = description;
            Current = current;
            Required = required;
            Position = position;
        }
    }

    public sealed class QuestProgress
    {
        public string Id { get; }
        public string Title { get; }
        public string Summary { get; }
        public string DeliveryHint { get; internal set; }
        public bool Secondary { get; }
        public QuestStatus Status { get; }
        public IReadOnlyList<QuestObjectiveProgress> Objectives { get; }
        public int ObjectiveIndex { get; }
        public Vector3? ActivePosition { get; }

        internal QuestProgress(QuestDefinition definition, QuestStatus status,
            QuestObjectiveProgress[] objectives, int index, Vector3? position)
        {
            Id = definition.id;
            Title = definition.title;
            Summary = definition.Summary;
            Secondary = definition.secondary;
            Status = status;
            Objectives = objectives;
            ObjectiveIndex = index;
            ActivePosition = position;
        }
    }

    public sealed partial class QuestCampaign
    {
        private Scene targetScene;
        private readonly Dictionary<string, RealmNpc> questNpcs = new();
        private readonly Dictionary<string, QuestMarker> questMarkers = new();
        private readonly Dictionary<int, FractureRift> questRifts = new();
        private readonly Dictionary<(WorldActivity.Kind, int, int), WorldActivity> questActivities = new();
        private readonly Dictionary<RegionalSeal, RealmFrontierGate> questGates = new();

        private static bool InConnectedWorld => SceneManager.GetActiveScene().name == "MundoOoo";
        public IEnumerable<string> QuestIds
        {
            get
            {
                foreach (var quest in definitions)
                    if (Status(quest, state) != QuestStatus.Locked) yield return quest.id;
            }
        }

        public bool TryGetQuestProgress(string questId, out QuestProgress progress)
        {
            progress = null;
            if (string.IsNullOrEmpty(questId) || !byId.TryGetValue(questId, out var quest)) return false;
            var status = Status(quest, state);
            int active = ObjectiveIndex(questId);
            var objectives = new QuestObjectiveProgress[quest.objectives.Length];
            for (int i = 0; i < objectives.Length; ++i)
            {
                var objective = quest.objectives[i];
                objectives[i] = new QuestObjectiveProgress(objective.description,
                    i < active ? objective.Required : CountForQuest(quest, objective, state), objective.Required,
                    ResolvePosition(objective));
            }
            var position = status switch
            {
                QuestStatus.Active => objectives[active].Position,
                QuestStatus.Available or QuestStatus.Ready => FindQuestNpc(quest.giverId)?.transform.position,
                _ => null
            };
            progress = new QuestProgress(quest, status, objectives, active, position);
            if (status == QuestStatus.Ready && FindQuestNpc(quest.giverId) is RealmNpc giver)
            {
                string realm = quest.giverId.Split('.')[0] switch
                {
                    "dulce" => "Reino Dulce", "helado" => "Reino Helado",
                    "fuego" => "Reino de Fuego", "noche" => "Nocheosfera", _ => "Ooo"
                };
                progress.DeliveryHint = $"Entrégala a {giver.HudName} ({realm})";
            }
            return true;
        }

        internal int MajorSealCount
        {
            get
            {
                int result = 0;
                for (int bit = 0; bit < 4; bit++)
                    if (HasRegionalSeal((RegionalSeal)(1 << bit), true)) result++;
                return result;
            }
        }

        internal bool IsPendingQuestStep(QuestDefinition quest, int index) =>
            CountForQuest(quest, quest.objectives[index], state) < quest.objectives[index].Required;

        internal QuestDefinition[] HudDefinitions => definitions;

        internal Vector3? HudAnchor(QuestDefinition definition, QuestStatus status)
        {
            if (status == QuestStatus.Active)
                return ResolvePosition(definition.objectives[ObjectiveIndex(definition.id)]);
            return FindQuestNpc(definition.giverId)?.transform.position;
        }

        internal bool IsObjectiveActive(QuestEvent type, string id)
        {
            foreach (var entry in state.quests)
            {
                if (entry.rewarded || !byId.TryGetValue(entry.id, out var quest) ||
                    entry.objectives >= quest.objectives.Length) continue;
                if (HasPendingEvent(quest, entry, state, type, id)) return true;
            }
            return false;
        }

        private string JournalObjective(QuestDefinition quest)
        {
            var objective = quest.objectives[ObjectiveIndex(quest.id)];
            return $"{objective.description} ({ObjectiveCount(objective, state)}/{objective.Required})";
        }

        private void Reconcile(CampaignSave progress)
        {
            foreach (var entry in progress.quests)
                if (!entry.rewarded) AdvanceKnown(byId[entry.id], entry, progress);
        }

        private static string OperationKey(QuestEvent type, string id) => $"{type}:{id}";

        private static int ObjectiveCount(QuestDefinition.Objective objective, CampaignSave save)
        {
            var id = objective.targetId;
            int required = objective.Required;
            switch (objective.eventType)
            {
                case QuestEvent.Purify: return save.purified.Contains(id) ? 1 : 0;
                case QuestEvent.Recruit: return save.recruited.Contains(id) ? 1 : 0;
                case QuestEvent.DefendNpc:
                case QuestEvent.Escort: return save.fieldOperations.Contains(OperationKey(objective.eventType, id)) ? 1 : 0;
            }
            if (!int.TryParse(id, out int first) || first < 0) return 0;
            switch (objective.eventType)
            {
                case QuestEvent.ClearRift: return CountTargets(save.rpg.cleared, first, required, 12);
                case QuestEvent.SolvePuzzle: return CountTargets(save.rpg.puzzles, first, required, 4);
                case QuestEvent.TimeTrial: return first < 4 && ((save.rpg.trials >> (first * 2)) & 3) > 0 ? 1 : 0;
                case QuestEvent.Fragment: return CountTargets(save.rpg.fragments, first, required, 20);
                case QuestEvent.Chest: return CountTargets(save.rpg.chests, first, required, 16);
                case QuestEvent.UnlockGate: return first != 0 && ((int)save.regionalSeals & first) == first ? 1 : 0;
                default: return 0;
            }
        }

        private static int CountTargets(int bits, int first, int required, int limit)
        {
            int count = 0;
            for (int i = first; i < limit && i - first < required; ++i)
                count += (bits >> i) & 1;
            return count;
        }

        private void RefreshTargets()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene == targetScene) return;
            targetScene = scene;
            questNpcs.Clear();
            questMarkers.Clear();
            questRifts.Clear();
            questActivities.Clear();
            questGates.Clear();
            foreach (var npc in UnityEngine.Object.FindObjectsByType<RealmNpc>())
                if (npc.gameObject.scene == scene && !string.IsNullOrEmpty(npc.NpcId)) questNpcs.TryAdd(npc.NpcId, npc);
            foreach (var marker in UnityEngine.Object.FindObjectsByType<QuestMarker>())
                if (marker.gameObject.scene == scene) questMarkers.TryAdd(marker.MarkerId, marker);
            foreach (var rift in UnityEngine.Object.FindObjectsByType<FractureRift>())
                if (rift.gameObject.scene == scene) questRifts.TryAdd(rift.Index, rift);
            foreach (var activity in UnityEngine.Object.FindObjectsByType<WorldActivity>())
                if (activity.gameObject.scene == scene) questActivities.TryAdd((activity.ActivityKind, activity.Index, activity.Step), activity);
            foreach (var gate in UnityEngine.Object.FindObjectsByType<RealmFrontierGate>())
                if (gate.gameObject.scene == scene) questGates.TryAdd(gate.RequiredSeal, gate);
        }

        internal RealmNpc FindQuestNpc(string id)
        {
            RefreshTargets();
            return questNpcs.GetValueOrDefault(id);
        }

        private Vector3? ResolvePosition(QuestDefinition.Objective objective)
        {
            RefreshTargets();
            string id = objective.targetId;
            switch (objective.eventType)
            {
                case QuestEvent.Talk:
                case QuestEvent.Purify:
                case QuestEvent.Recruit:
                case QuestEvent.Escort:
                    return FindQuestNpc(id)?.transform.position;
                case QuestEvent.Explore:
                    return questMarkers.GetValueOrDefault(id)?.transform.position;
            }
            if (!int.TryParse(id, out int index)) return null;
            switch (objective.eventType)
            {
                case QuestEvent.UnlockGate:
                    return questGates.GetValueOrDefault((RegionalSeal)index)?.transform.position;
                case QuestEvent.DefendNpc:
                    return questRifts.GetValueOrDefault(index)?.transform.position;
                case QuestEvent.ClearRift:
                    for (int i = index; i < index + objective.Required; ++i)
                        if (!RiftCleared(i)) return questRifts.GetValueOrDefault(i)?.transform.position;
                    return questRifts.GetValueOrDefault(index)?.transform.position;
                case QuestEvent.SolvePuzzle: return ActivityPosition(WorldActivity.Kind.Puzzle, index);
                case QuestEvent.TimeTrial: return ActivityPosition(WorldActivity.Kind.Trial, index);
                case QuestEvent.Fragment:
                    for (int i = index; i < index + objective.Required; ++i)
                        if (!FragmentFound(i)) return ActivityPosition(WorldActivity.Kind.Fragment, i);
                    return ActivityPosition(WorldActivity.Kind.Fragment, index);
                case QuestEvent.Chest:
                    for (int i = index; i < index + objective.Required; ++i)
                        if (!ChestOpened(i)) return ActivityPosition(WorldActivity.Kind.Chest, i);
                    return ActivityPosition(WorldActivity.Kind.Chest, index);
                default: return null;
            }
        }

        private Vector3? ActivityPosition(WorldActivity.Kind kind, int id)
        {
            var start = questActivities.GetValueOrDefault((kind, id, 0));
            if (!start) return null;
            var step = questActivities.GetValueOrDefault((kind, id, start.ActiveStep));
            return (step ? step : start).transform.position;
        }
    }
}
