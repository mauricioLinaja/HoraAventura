using UnityEngine;

namespace HoraAventura
{
    [RequireComponent(typeof(CombatTarget))]
    public sealed class RealmBoss : MonoBehaviour
    {
        [SerializeField, Min(1)] private int soloHealth = 260;
        [SerializeField, Min(1)] private int healthPerAlly = 120;
        [SerializeField, Min(1)] private int damage = 18;
        [SerializeField, Min(1)] private float radius = 3;
        [SerializeField, Min(1)] private float reach = 6;
        [SerializeField] private Color tint = Color.cyan;
        [SerializeField] private Material ringMaterial;
        [SerializeField] private GameObject secondForm;
        [SerializeField] private string attackPose, secondAttackPose;
        [SerializeField] private bool finalEncounter;
        [SerializeField] private string thirdAttackPose, fourthAttackPose;
        [SerializeField] private string transitionPose, revealPose;
        private CombatTarget encounter;
        private LineRenderer ring;
        private Vector3 center;
        private float resolvesAt, readyAt;
        private bool engaged, pendingForm;
        private Vector3 renderedCenter;
        private byte renderedPhase;

        public byte Phase { get; private set; } = 1;
        public float Reach => reach;
        public float WarningRadius => radius * (1f + .26f * (Phase - 1));
        public bool TelegraphActive => resolvesAt > 0f;
        public Vector3 WarningCenter => center;

        private void Awake() => encounter = GetComponent<CombatTarget>();

        internal void Begin()
        {
            if (!RealmSession.HasAuthority || engaged) return;
            engaged = true;
            int players = 0;
            foreach (var player in PlayerCombat.ActivePlayers)
                if (player && player.Health) players++;
            encounter.Health.SetMaximum(soloHealth + healthPerAlly * (Mathf.Clamp(players, 1, 5) - 1), true);
        }

        internal void Tick(PlayerCombat target)
        {
            if (!RealmSession.HasAuthority) return;
            if (TelegraphActive)
            {
                if (Time.time >= resolvesAt) Resolve();
                return;
            }
            if (Time.time < readyAt) return;
            if (pendingForm)
            {
                pendingForm = false;
                encounter.SwitchCorruptedVisual(secondForm);
                encounter.TransitionPose(revealPose);
                readyAt = Time.time + 1.05f;
                return;
            }
            if (!target || !encounter.InRange(target)) return;
            Begin();
            center = Phase switch
            {
                2 when finalEncounter => transform.position,
                3 => target.transform.position + target.transform.forward * 1.8f,
                4 => Vector3.Lerp(transform.position, target.transform.position, .45f),
                _ => target.transform.position
            };
            if (Physics.Raycast(center + Vector3.up, Vector3.down, out var floor, 4f, 1, QueryTriggerInteraction.Ignore))
                center.y = floor.point.y;
            resolvesAt = Time.time + (Phase == 1 ? 1.08f : Phase == 2 ? .86f : Phase == 3 ? 1.13f : 1.33f);
            ShowRing(true, center);
            var authored = Phase switch { 2 => secondAttackPose, 3 => thirdAttackPose, 4 => fourthAttackPose, _ => attackPose };
            encounter.PlayBossPose(!finalEncounter && !InSecondForm ? encounter.NextAttackPose(authored) : authored);
        }

        internal int LimitPhaseDamage(int damage)
        {
            if (!finalEncounter || Phase >= 4) return damage;
            int floor = encounter.Health.Maximum * (4 - Phase) / 4;
            return Mathf.Min(damage, Mathf.Max(1, encounter.Health.Current - floor));
        }

        internal void OnDamage()
        {
            if (!RealmSession.HasAuthority) return;
            if (encounter.Health.Depleted) { Cancel(); return; }
            int phases = finalEncounter ? 4 : 2;
            if (Phase >= phases || encounter.Health.Current > encounter.Health.Maximum * (phases - Phase) / phases) return;
            if (Phase == 1 && secondForm && !string.IsNullOrEmpty(transitionPose))
            {
                pendingForm = true;
                encounter.TransitionPose(transitionPose);
            }
            SetPhase((byte)(Phase + 1));
            if (!pendingForm && Phase == 2) encounter.TransitionPose(transitionPose);
            Cancel();
            readyAt = Time.time + (pendingForm ? 1.05f : .85f);
        }

        internal bool InSecondForm => secondForm && secondForm.activeSelf;
        internal void ApplyPhase(byte phase, bool switched)
        {
            Phase = phase;
            if (switched && secondForm && !secondForm.activeSelf) encounter.SwitchCorruptedVisual(secondForm);
        }

        private void SetPhase(byte phase)
        {
            if (phase == Phase) return;
            Phase = phase;
            if (secondForm && phase >= 2 && !pendingForm && encounter.State != CorruptionState.Purified)
                encounter.SwitchCorruptedVisual(secondForm);
        }

        internal void ApplyWarning(bool active, Vector3 position)
        {
            if (!RealmSession.HasAuthority) ShowRing(active, position);
        }

        internal void Cancel()
        {
            resolvesAt = 0f;
            ShowRing(false, center);
        }

        private void Resolve()
        {
            Cancel();
            readyAt = Time.time + (Phase == 1 ? 1.65f : 1.15f);
            float limit = WarningRadius * WarningRadius;
            foreach (var player in PlayerCombat.ActivePlayers)
            {
                if (!player || !player.Health || player.Health.Depleted) continue;
                var distance = player.transform.position - center;
                if (Mathf.Abs(distance.y) > 2.2f || distance.x * distance.x + distance.z * distance.z > limit) continue;
                if (Physics.Linecast(center + Vector3.up * .75f, player.transform.position + Vector3.up * .8f, 1,
                    QueryTriggerInteraction.Ignore)) continue;
                player.ReceiveHit(damage + 4 * (Phase - 1));
            }
            encounter.ShowBossImpact(center, tint);
        }

        private void ShowRing(bool active, Vector3 position)
        {
            if (!active)
            {
                if (ring) ring.enabled = false;
                return;
            }
            if (!ring)
            {
                ring = new GameObject("Aviso de área").AddComponent<LineRenderer>();
                ring.transform.SetParent(transform, false);
                ring.useWorldSpace = true;
                ring.loop = true;
                ring.positionCount = 40;
                ring.sharedMaterial = ringMaterial;
                ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if (ring.enabled && renderedCenter == position && renderedPhase == Phase) return;
            renderedCenter = position;
            renderedPhase = Phase;
            ring.startColor = ring.endColor = tint;
            ring.startWidth = ring.endWidth = Phase >= 2 ? .14f : .10f;
            ring.enabled = true;
            for (int i = 0; i < ring.positionCount; i++)
            {
                float angle = i * (2f * Mathf.PI / ring.positionCount);
                ring.SetPosition(i, position + new Vector3(Mathf.Cos(angle) * WarningRadius, .11f, Mathf.Sin(angle) * WarningRadius));
            }
        }
    }
}
