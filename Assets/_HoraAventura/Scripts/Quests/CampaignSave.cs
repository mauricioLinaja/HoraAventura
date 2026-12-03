using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace HoraAventura
{
    [Serializable]
    internal sealed class CampaignSave
    {
        public const int Schema = 2;

        [Serializable]
        public sealed class QuestEntry
        {
            public string id;
            public int objectives;
            public bool rewarded;
        }

        public int version;
        public RpgSave rpg = new RpgSave();
        public bool finalCompleted;
        public RegionalSeal regionalSeals;
        public List<QuestEntry> quests = new List<QuestEntry>();
        public List<string> purified = new List<string>();
        public List<string> recruited = new List<string>();
        public List<string> fieldOperations = new List<string>();

        public CampaignSave Clone() => JsonUtility.FromJson<CampaignSave>(JsonUtility.ToJson(this));
    }

    internal sealed class CampaignStorage
    {
        private readonly string path;
        private bool primaryVerified;
        public bool WasRecovered { get; private set; }
        public string Error { get; private set; }
        private bool readOnly;

        public CampaignStorage()
        {
            path = Path.Combine(Application.persistentDataPath, "campaign", "progress.json");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            string testPath = Environment.GetEnvironmentVariable("HORA_AVENTURA_QUEST_TEST_SAVE");
            if (!string.IsNullOrWhiteSpace(testPath)) path = testPath;
#endif
        }

        public CampaignSave Load(Func<CampaignSave, bool> validate)
        {
            var result = TryRead(path, validate, out bool newer);
            if (result != null)
            {
                primaryVerified = true;
                return result;
            }

            if (!newer)
            {
                result = TryRead(path + ".bak", validate, out newer);
                if (result != null)
                {
                    WasRecovered = true;
                    return result;
                }
            }

            if (newer || File.Exists(path) || File.Exists(path + ".bak"))
            {
                readOnly = true;
                Error = newer ? "El guardado requiere una versión más reciente." :
                    "No se pudo leer el guardado ni su copia. Se conservaron los archivos.";
            }
            return new CampaignSave { version = CampaignSave.Schema };
        }

        private static CampaignSave TryRead(string file, Func<CampaignSave, bool> validate, out bool newer)
        {
            newer = false;
            if (!File.Exists(file)) return null;
            try
            {
                var state = JsonUtility.FromJson<CampaignSave>(File.ReadAllText(file));
                if (state == null) return null;
                if (state.version == 1) { state.rpg = new RpgSave(); state.version = CampaignSave.Schema; }
                newer = state.version > CampaignSave.Schema;
                return !newer && state.version == CampaignSave.Schema && validate(state) ? state : null;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                return null;
            }
        }

        public bool Save(CampaignSave state)
        {
            if (readOnly) return false;
            string temporary = path + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                byte[] payload = Encoding.UTF8.GetBytes(JsonUtility.ToJson(state, true));
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(payload, 0, payload.Length);
                    stream.Flush(true);
                }

                if (File.Exists(path))
                    File.Replace(temporary, path, primaryVerified ? path + ".bak" : null);
                else
                    File.Move(temporary, path);
                primaryVerified = true;
                Error = null;
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Error = "No se pudo guardar el progreso. Puedes reintentar la interacción.";
                return false;
            }
        }
    }
}
