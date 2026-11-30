using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace HoraAventura
{
    public sealed class QuestCampaign
    {
        private static QuestCampaign instance;
        internal const string ResourceFolder = "Quests";
        public static QuestCampaign Current => instance ??= new QuestCampaign();

        private readonly CampaignStorage storage = new CampaignStorage();
        private readonly QuestDefinition[] definitions;
        private readonly Dictionary<string, QuestDefinition> byId;
        private CampaignSave state;
        private string cachedSnapshot;
        public event Action Changed;
        public bool RecoveredBackup => storage.WasRecovered;
        public string SaveMessage => storage.Error;
        public int Seals => state.quests.Where(q => q.rewarded).Sum(q => byId[q.id].reward);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearSession() => instance = null;

        private QuestCampaign()
        {
            definitions = Resources.LoadAll<QuestDefinition>(ResourceFolder)
                .OrderBy(q => q.secondary).ThenBy(q => q.id, StringComparer.Ordinal).ToArray();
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
            foreach (var q in definitions)
            {
                if (q.giverId != npcId) continue;
                switch (Status(q, state))
                {
                    case QuestStatus.Available:
                        return new QuestDialogue(q.offer, q.id, DialogueAction.Accept);
                    case QuestStatus.Ready:
                        return new QuestDialogue(q.turnIn, q.id, DialogueAction.Claim);
                    case QuestStatus.Active:
                        return new QuestDialogue(q.reminder);
                    case QuestStatus.Rewarded:
                        return new QuestDialogue(q.completed);
                }
            }
            return new QuestDialogue(residentLines);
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
            if (type == QuestEvent.Recruit && updated.purified.Contains(subjectId) && !updated.recruited.Contains(subjectId))
            {
                updated.recruited.Add(subjectId);
                changed = true;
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
                if (objective.eventType != type || objective.targetId != id) continue;
                ++entry.objectives;
                AdvanceKnown(q, entry, progress);
                changed = true;
            }
            return changed;
        }

        private static void AdvanceKnown(QuestDefinition q, CampaignSave.QuestEntry entry, CampaignSave progress)
        {
            while (entry.objectives < q.objectives.Length)
            {
                var objective = q.objectives[entry.objectives];
                if ((objective.eventType == QuestEvent.Purify && progress.purified.Contains(objective.targetId)) ||
                    (objective.eventType == QuestEvent.Recruit && progress.recruited.Contains(objective.targetId)))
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
            if (data.quests == null || data.purified == null || data.recruited == null) return false;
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

        private bool Commit(CampaignSave next)
        {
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
            foreach (var q in definitions)
            {
                var status = Status(q, state);
                if (status == QuestStatus.Locked) continue;
                GUILayout.Label((q.secondary ? "Secundaria · " : "Principal · ") + q.title);
                string text = status switch
                {
                    QuestStatus.Active => q.objectives[ObjectiveIndex(q.id)].description,
                    QuestStatus.Ready => "Vuelve con quien te dio la misión.",
                    QuestStatus.Rewarded => "Recompensa recibida",
                    _ => q.reminder[0]
                };
                GUILayout.Label(text, GUILayout.ExpandWidth(true));
            }
            if (storage.Error != null) GUILayout.Label(storage.Error);
            else if (storage.WasRecovered) GUILayout.Label("Progreso recuperado de la copia de respaldo.");
            GUILayout.EndArea();
        }
    }
}
