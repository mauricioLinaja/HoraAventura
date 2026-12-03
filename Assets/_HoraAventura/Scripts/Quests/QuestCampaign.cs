using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace HoraAventura
{
    public sealed partial class QuestCampaign
    {
        private static QuestCampaign instance;
        internal const string ResourceFolder = "Quests";
        public static QuestCampaign Current => instance ??= new QuestCampaign();

        private readonly CampaignStorage storage = new CampaignStorage();
        private readonly QuestDefinition[] definitions;
        private readonly Dictionary<string, QuestDefinition> byId;
        private CampaignSave state;
        private string cachedSnapshot;
        private Vector2 journalScroll;
        public event Action Changed;
        public bool RecoveredBackup => storage.WasRecovered;
        public string SaveMessage => storage.Error;
        public bool FinalCompleted => state.finalCompleted;
        internal bool FinalUnlocked => HasRegionalSeal(RegionalSeal.All, true) || (!InConnectedWorld && Status("noche.eco") == QuestStatus.Rewarded);

        internal bool HasRegionalSeal(RegionalSeal required, bool all)
        {
            var unlocked = state.regionalSeals & required;
            return all ? unlocked == required : unlocked != RegionalSeal.None;
        }

        internal bool CompleteFinal()
        {
            if (!RealmSession.HasAuthority || !FinalUnlocked) return false;
            if (state.finalCompleted) return true;
            var next = state.Clone();
            if (!next.purified.Contains(FinalBattle.BossId)) next.purified.Add(FinalBattle.BossId);
            next.finalCompleted = true;
            return Commit(next);
        }

        public int Seals => state.quests.Where(q => q.rewarded).Sum(q => byId[q.id].reward);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearSession() => instance = null;

        private QuestCampaign()
        {
            definitions = Resources.LoadAll<QuestDefinition>(ResourceFolder)
                .OrderByDescending(q => q.connectedWorld).ThenBy(q => q.secondary).ThenBy(q => q.id, StringComparer.Ordinal).ToArray();
            byId = definitions.ToDictionary(q => q.id, StringComparer.Ordinal);
            state = RealmSession.HasAuthority ? storage.Load(Validate) : new CampaignSave { version = CampaignSave.Schema };
        }

        internal static void BeginSession() => instance = null;

        internal string ExportSnapshot() => cachedSnapshot ??= JsonUtility.ToJson(state);

        internal bool ApplySnapshot(string snapshot)
        {
            if (RealmSession.HasAuthority || snapshot == cachedSnapshot) return false;
            var imported = JsonUtility.FromJson<CampaignSave>(snapshot);
            if (imported == null || imported.version != CampaignSave.Schema || !Validate(imported)) return false;
            state = imported;
            cachedSnapshot = snapshot;
            Changed?.Invoke();
            return true;
        }

        public QuestStatus Status(string id) => byId.TryGetValue(id, out var q) ? Status(q, state) : QuestStatus.Locked;
        public int ObjectiveIndex(string id) => Entry(state, id)?.objectives ?? 0;
        public bool WasPurified(string id) => state.purified.Contains(id);
        public bool WasRecruited(string id) => state.recruited.Contains(id);

        public QuestDialogue DialogueFor(string npcId, string[] residentLines)
        {
            QuestDefinition available = null;
            QuestDefinition active = null;
            QuestDefinition rewarded = null;
            foreach (var q in definitions)
            {
                if (q.giverId != npcId) continue;
                switch (Status(q, state))
                {
                    case QuestStatus.Ready:
                        return new QuestDialogue(q.turnIn, q.id, DialogueAction.Claim, q.completionAnimation, q.completionNpc);
                    case QuestStatus.Available:
                        available ??= q;
                        break;
                    case QuestStatus.Active:
                        active ??= q;
                        break;
                    case QuestStatus.Rewarded:
                        rewarded ??= q;
                        break;
                }
            }

            if (definitions.Any(q => NeedsTalk(q, npcId))) return new QuestDialogue(residentLines);
            if (available) return new QuestDialogue(available.offer, available.id, DialogueAction.Accept);
            if (active) return new QuestDialogue(active.reminder);
            // An earlier reward should never replace a briefing for another mission.
            if (rewarded)
                return new QuestDialogue(rewarded.completed);
            return new QuestDialogue(residentLines);
        }

        private bool NeedsTalk(QuestDefinition q, string npcId)
        {
            if (Status(q, state) != QuestStatus.Active) return false;
            var objective = q.objectives[ObjectiveIndex(q.id)];
            return objective.eventType == QuestEvent.Talk && objective.targetId == npcId;
        }

        public bool FinishDialogue(string npcId, QuestDialogue dialogue)
        {
            if (!RealmSession.HasAuthority) return false;
            var updated = state.Clone();
            if (dialogue.Action != DialogueAction.Talk)
            {
                if (dialogue.QuestId == null || !byId.TryGetValue(dialogue.QuestId, out var q) || q.giverId != npcId)
                    return false;
                if (dialogue.Action == DialogueAction.Accept)
                {
                    if (Status(q, updated) != QuestStatus.Available) return false;
                    var entry = new CampaignSave.QuestEntry { id = q.id };
                    updated.quests.Add(entry);
                    AdvanceKnown(q, entry, updated);
                }
                else
                {
                    if (Status(q, updated) != QuestStatus.Ready) return false;
                    Entry(updated, q.id).rewarded = true;
                    if (q.connectedWorld) Reward(updated.rpg, q.secondary ? 60 : 95, q.secondary ? 3 : 6);
                }
            }

            bool advanced = Advance(updated, QuestEvent.Talk, npcId);
            return dialogue.Action == DialogueAction.Talk && !advanced || Commit(updated);
        }

        public bool Record(QuestEvent type, string subjectId)
        {
            if (!RealmSession.HasAuthority || string.IsNullOrEmpty(subjectId)) return false;
            var updated = state.Clone();
            bool changed = false;
            if (type == QuestEvent.Purify && !updated.purified.Contains(subjectId))
            {
                updated.purified.Add(subjectId);
                changed = true;
            }
            if (type == QuestEvent.Recruit && !updated.purified.Contains(subjectId)) return false;
            if (type == QuestEvent.Recruit && !updated.recruited.Contains(subjectId))
            {
                updated.recruited.Add(subjectId);
                changed = true;
            }
            if (type == QuestEvent.DefendNpc || type == QuestEvent.Escort)
            {
                if (!IsObjectiveActive(type, subjectId)) return false;
                string operation = OperationKey(type, subjectId);
                if (!updated.fieldOperations.Contains(operation))
                {
                    updated.fieldOperations.Add(operation);
                    changed = true;
                }
            }
            changed |= Advance(updated, type, subjectId);
            return !changed || Commit(updated);
        }

        private bool Advance(CampaignSave progress, QuestEvent type, string id)
        {
            bool changed = false;
            foreach (var q in definitions)
            {
                var entry = Entry(progress, q.id);
                if (entry == null || entry.rewarded || entry.objectives >= q.objectives.Length) continue;
                var objective = q.objectives[entry.objectives];
                if (type == QuestEvent.Talk || type == QuestEvent.Explore)
                {
                    if (objective.eventType != type || objective.targetId != id) continue;
                    ++entry.objectives;
                    changed = true;
                }
                int before = entry.objectives;
                AdvanceKnown(q, entry, progress);
                changed |= before != entry.objectives;
            }
            return changed;
        }

        private static void AdvanceKnown(QuestDefinition q, CampaignSave.QuestEntry entry, CampaignSave progress)
        {
            while (entry.objectives < q.objectives.Length)
            {
                var objective = q.objectives[entry.objectives];
                if (objective.eventType == QuestEvent.UnlockGate && q.grantsSeal != RegionalSeal.None)
                    progress.regionalSeals |= q.grantsSeal;
                if (ObjectiveCount(objective, progress) >= objective.Required)
                    ++entry.objectives;
                else
                    return;
            }
        }

        private static CampaignSave.QuestEntry Entry(CampaignSave save, string id) => save.quests.Find(q => q.id == id);

        private QuestStatus Status(QuestDefinition q, CampaignSave save)
        {
            var entry = Entry(save, q.id);
            if (entry != null)
                return entry.rewarded ? QuestStatus.Rewarded : entry.objectives == q.objectives.Length ? QuestStatus.Ready : QuestStatus.Active;
            if (q.connectedWorld && !InConnectedWorld) return QuestStatus.Locked;
            if (q.id.StartsWith("acto.", StringComparison.Ordinal) && InConnectedWorld) return QuestStatus.Locked;
            return string.IsNullOrEmpty(q.prerequisiteId) || Entry(save, q.prerequisiteId)?.rewarded == true
                ? QuestStatus.Available : QuestStatus.Locked;
        }

        public bool CanExplore(string id) => definitions.Any(q =>
        {
            var entry = Entry(state, q.id);
            if (entry == null || entry.rewarded || entry.objectives >= q.objectives.Length) return false;
            var objective = q.objectives[entry.objectives];
            return objective.eventType == QuestEvent.Explore && objective.targetId == id;
        });

        private bool Validate(CampaignSave data)
        {
            if (!ValidateRpg(data.rpg) || data.quests == null || data.purified == null || data.recruited == null) return false;
            data.fieldOperations ??= new List<string>();
            var ids = new HashSet<string>();
            foreach (var entry in data.quests)
            {
                if (entry == null || string.IsNullOrEmpty(entry.id) || !ids.Add(entry.id) ||
                    !byId.TryGetValue(entry.id, out var q) || entry.objectives < 0 ||
                    entry.objectives > q.objectives.Length || (entry.rewarded && entry.objectives != q.objectives.Length))
                    return false;
                if (!string.IsNullOrEmpty(q.prerequisiteId) && !data.quests.Any(e => e != null && e.id == q.prerequisiteId && e.rewarded))
                    return false;
            }
            return data.purified.All(x => !string.IsNullOrEmpty(x)) &&
                data.recruited.All(x => !string.IsNullOrEmpty(x) && data.purified.Contains(x));
        }

        private bool Commit(CampaignSave next, int explicitSupplyHero = -1)
        {
            if (Entry(next, "acto.dulce")?.rewarded == true) next.regionalSeals |= RegionalSeal.Dulce;
            if (Entry(next, "acto.helado")?.rewarded == true) next.regionalSeals |= RegionalSeal.Helado;
            if (Entry(next, "acto.fuego")?.rewarded == true) next.regionalSeals |= RegionalSeal.Fuego;
            if (Entry(next, "acto.noche")?.rewarded == true) next.regionalSeals |= RegionalSeal.Nocheosfera;
            Reconcile(next);
            foreach (var combat in PlayerCombat.ActivePlayers)
                if (combat && combat.TryGetComponent<RealmPlayer>(out var player) &&
                    player.IsAuthoritative && player.CharacterIndex != explicitSupplyHero)
                    next.rpg.energy[player.CharacterIndex] = player.DodgeEnergy;
            if (!storage.Save(next)) return false;
            state = next;
            cachedSnapshot = null;
            Changed?.Invoke();
            return true;
        }

        public void DrawJournal()
        {
            float width = Mathf.Min(320f, Screen.width * .36f);
            GUILayout.BeginArea(new Rect(Screen.width - width - 16, 16, width, 295f), GUI.skin.box);
            GUILayout.Label($"Misiones · Sellos de Luz {Seals}");
            GUILayout.Label($"Aliados rescatados y reclutados: {state.recruited.Count}");
            journalScroll = GUILayout.BeginScrollView(journalScroll);
            foreach (var q in definitions.OrderBy(q => Status(q, state) == QuestStatus.Rewarded))
            {
                var status = Status(q, state);
                if (status == QuestStatus.Locked) continue;
                GUILayout.Label((q.secondary ? "Secundaria · " : "Principal · ") + q.title);
                string text = status switch
                {
                    QuestStatus.Active => JournalObjective(q),
                    QuestStatus.Ready => "Vuelve con quien te dio la misión.",
                    QuestStatus.Rewarded => "Recompensa recibida",
                    _ => q.reminder[0]
                };
                GUILayout.Label(text, GUILayout.ExpandWidth(true));
            }
            if (Status("noche.eco") == QuestStatus.Rewarded) GUILayout.Label("Los cuatro reinos están avisados.");
            GUILayout.EndScrollView();
            if (storage.Error != null) GUILayout.Label(storage.Error);
            else if (storage.WasRecovered) GUILayout.Label("Progreso recuperado de la copia de respaldo.");
            GUILayout.EndArea();
        }
    }
}
