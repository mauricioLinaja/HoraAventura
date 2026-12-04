using UnityEngine;

namespace HoraAventura
{
    public sealed class FractureRift : WorldInteractable
    {
        [SerializeField] private int index;
        [SerializeField] private string title;
        [SerializeField] private CombatTarget[] fighters;
        private int wave;
        private float nextWave, emptySince;
        private bool challenge;
        [SerializeField] private RealmNpc ritualKeeper;
        private bool defending;
        private int keeperHealth;
        private string QuestTarget => index.ToString(System.Globalization.CultureInfo.InvariantCulture);
        internal Vector3 DefenderPosition => ritualKeeper.transform.position;
        internal void DamageDefender(int damage)
        {
            if (!RealmSession.HasAuthority || !defending) return;
            keeperHealth -= damage;
            if (keeperHealth <= 0) ResetArena();
        }
        public int Index => index;
        public int Wave => wave;
        internal bool HasVisibleFighters
        {
            get
            {
                if (RealmSession.HasAuthority) return wave > 0;
                foreach (var fighter in fighters)
                    if (fighter && fighter.GetComponent<RealmNpc>().RiftActive) return true;
                return false;
            }
        }
        private bool Cleared => QuestCampaign.Current.RiftCleared(index);
        public override bool CanInteract => wave == 0;
        public override string InteractionLabel => ritualKeeper && QuestCampaign.Current.IsObjectiveActive(QuestEvent.DefendNpc, QuestTarget)
            ? title + " · Iniciar defensa del ritual" : title + (Cleared ? " · Repetir desafío" : " · Abrir grieta");

        public override void Interact(GameObject actor)
        {
            if (!RealmSession.HasAuthority || wave != 0 || !actor.TryGetComponent<PlayerCombat>(out var player) ||
                player.Health.Depleted || (actor.transform.position-transform.position).sqrMagnitude > 10f) return;
            defending = ritualKeeper && QuestCampaign.Current.IsObjectiveActive(QuestEvent.DefendNpc, QuestTarget);
            if (defending && !ritualKeeper.BeginRitual(this)) { defending = false; return; }
            keeperHealth = 105;
            challenge = Cleared;
            emptySince = 0;
            Advance();
        }

        private void Advance()
        {
            wave++;
            nextWave = 0;
            if (wave == 5)
            {
                if (defending ? QuestCampaign.Current.Record(QuestEvent.DefendNpc, QuestTarget)
                    : QuestCampaign.Current.ClearRift(index, challenge)) ResetArena();
                else { wave = 4; nextWave = Time.time + 3; }
                return;
            }
            int party = 0;
            foreach (var actor in PlayerCombat.ActivePlayers)
                if (actor.Health && !actor.Health.Depleted && (actor.transform.position-transform.position).sqrMagnitude < 32f*32f) party++;
            int health = (wave == 4 ? 150 : 32 + wave * 12) + (challenge ? 24 : 0) + Mathf.Max(0,party-1)*18;
            for (int i=0; i<fighters.Length; i++)
            {
                var fighter = fighters[i];
                bool active = wave == 4 ? i == fighters.Length-1 : i < fighters.Length-1 && i < wave + 1;
                var npc = fighter.GetComponent<RealmNpc>();
                npc.SetRiftFighter(active, health);
                npc.RitualTarget = defending && active ? this : null;
            }
        }

        private void ResetArena()
        {
            foreach (var fighter in fighters)
            {
                var npc = fighter.GetComponent<RealmNpc>();
                npc.RitualTarget = null;
                npc.SetRiftFighter(false, 1);
            }
            if (defending) ritualKeeper.EndRitual();
            defending = false;
            nextWave = emptySince = 0;
            wave = 0;
        }

        private void Update()
        {
            if (!RealmSession.HasAuthority || wave == 0) return;
            bool near = false;
            foreach (var actor in PlayerCombat.ActivePlayers)
                if (actor.Health && !actor.Health.Depleted && (actor.transform.position-transform.position).sqrMagnitude < 37f*37f)
                { near = true; break; }
            if (near) emptySince = 0;
            else if (emptySince == 0) emptySince = Time.time;
            else if (Time.time - emptySince > 12) { ResetArena(); return; }

            foreach (var fighter in fighters)
                if (fighter.GetComponent<RealmNpc>().RiftActive && !fighter.Health.Depleted) return;
            if (nextWave == 0) nextWave = Time.time + .8f;
            else if (Time.time >= nextWave) Advance();
        }
    }
}
