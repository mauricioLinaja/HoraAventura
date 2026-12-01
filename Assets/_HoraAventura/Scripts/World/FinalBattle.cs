using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    public sealed class FinalBattle : MonoBehaviour
    {
        public const string BossId = "final.eco";
        public const string SceneName = "SantuarioFractura";
        private enum Stage : byte { Gathering, Combat, Purify, Victory, Complete }

        [Serializable]
        private struct Ally
        {
            public string id;
            public GameObject model;
        }

        [SerializeField] private Ally[] allies;
        [SerializeField] private RealmNpc guardian;
        [SerializeField] private PlayableDirector opening, ending;
        [SerializeField] private Camera cinematicCamera;
        [SerializeField] private GameObject fracture;
        [SerializeField] private GameObject healed;
        private static FinalBattle current;
        private Stage stage;
        private double stageAt;
        private PlayableDirector playing;
        private uint roster;
        private float supportAt;
        private bool initialized;

        internal static FinalBattle Current => current && current.gameObject.scene == SceneManager.GetActiveScene() ? current : null;
        internal static bool LocksControls => Current && (current.stage == Stage.Gathering || current.stage == Stage.Victory);
        internal static bool BlocksBoss(string id) => id == BossId && Current && current.stage != Stage.Combat;
        private double Clock => RealmSession.InRoom ? RealmSession.Current.GameClock : Time.unscaledTimeAsDouble;
        public int AllyCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < allies.Length; i++) if ((roster & (1u << i)) != 0) count++;
                return count;
            }
        }
        public string StateName => stage.ToString();

        private void Awake()
        {
            current = this;
            cinematicCamera.gameObject.SetActive(false);
            foreach (var ally in allies) ally.model.SetActive(false);
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
        }

        private void Update()
        {
            if (RealmSession.HasAuthority)
            {
                if (!initialized && PlayerCombat.ActivePlayers.Any(p => p && p.Health))
                {
                    var campaign = QuestCampaign.Current;
                    uint mask = 0;
                    for (int i = 0; i < allies.Length; i++)
                        if (campaign.WasRecruited(allies[i].id)) mask |= 1u << i;
                    ApplyRoster(mask);
                    SetStage(campaign.FinalCompleted ? Stage.Complete : Stage.Gathering, Clock);
                    initialized = true;
                }

                if (initialized)
                {
                    if (stage == Stage.Gathering && Clock - stageAt >= opening.duration) SetStage(Stage.Combat, Clock);
                    if (stage == Stage.Combat && guardian.State == NpcState.Weakened) SetStage(Stage.Purify, Clock);
                    if (stage == Stage.Victory && Clock - stageAt >= ending.duration) SetStage(Stage.Complete, Clock);
                    if (stage == Stage.Combat && roster != 0 && Time.unscaledTime >= supportAt)
                    {
                        supportAt = Time.unscaledTime + 12f;
                        foreach (var player in PlayerCombat.ActivePlayers)
                            if (player && player.Health && !player.Health.Depleted) player.Health.Recover(AllyCount * 2);
                    }
                }
            }

            if (!initialized) return;
            var shot = stage == Stage.Gathering ? opening : stage == Stage.Victory ? ending : null;
            if (shot == playing) return;
            if (playing) playing.Stop();
            playing = shot;
            cinematicCamera.gameObject.SetActive(shot != null);
            if (!shot) return;
            shot.time = Math.Max(0, Math.Min(shot.duration, Clock - stageAt));
            shot.Play();
        }

        internal bool Purify()
        {
            if (!RealmSession.HasAuthority || stage != Stage.Purify || !QuestCampaign.Current.CompleteFinal()) return false;
            SetStage(Stage.Victory, Clock);
            return true;
        }

        private void SetStage(Stage next, double timestamp)
        {
            stage = next;
            stageAt = timestamp;
            bool closed = stage == Stage.Victory || stage == Stage.Complete;
            fracture.SetActive(!closed);
            healed.SetActive(closed);
        }

        private void ApplyRoster(uint received)
        {
            if (roster == received) return;
            roster = received;
            for (int i = 0; i < allies.Length; i++) allies[i].model.SetActive((roster & (1u << i)) != 0);
        }

        internal FinalBattleFrame Capture() => new FinalBattleFrame
        {
            stage = (byte)stage, changedAt = stageAt, roster = roster, initialized = initialized
        };

        internal void Apply(FinalBattleFrame frame)
        {
            if (RealmSession.HasAuthority || !frame.initialized) return;
            initialized = true;
            ApplyRoster(frame.roster);
            if ((byte)stage != frame.stage || stageAt != frame.changedAt) SetStage((Stage)frame.stage, frame.changedAt);
        }

        private void OnGUI()
        {
            if (!initialized) return;
            string label = stage switch
            {
                Stage.Gathering => "Reunión en el Santuario",
                Stage.Combat => $"Eco de la Fractura · Fase {guardian.GetComponent<RealmBoss>().Phase}/4",
                Stage.Purify => "Acércate al Eco y pulsa E para purificar la Fractura",
                Stage.Victory => "La Fractura se está cerrando",
                _ => "La Fractura está cerrada"
            };
            GUI.Box(new Rect((Screen.width - 420) * .5f, 20, 420, 45), $"{label}\nAliados reunidos: {AllyCount}");
        }
    }
}
