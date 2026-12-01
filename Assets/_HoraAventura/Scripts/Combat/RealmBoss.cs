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
        private CombatTarget encounter;
        private LineRenderer ring;
        private Vector3 center;
        private float resolvesAt, readyAt;
        private bool engaged;
        private Vector3 renderedCenter;
        private byte renderedPhase;

        public byte Phase { get; private set; } = 1;
        public float Reach => reach;
        public float WarningRadius => radius * (Phase == 2 ? 1.26f : 1f);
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
            if (!target || Time.time < readyAt || !encounter.InRange(target)) return;
            Begin();
            center = target.transform.position;
            if (Physics.Raycast(center + Vector3.up, Vector3.down, out var floor, 4f, 1, QueryTriggerInteraction.Ignore))
                center.y = floor.point.y;
            resolvesAt = Time.time + (Phase == 1 ? 1.08f : .86f);
            ShowRing(true, center);
            encounter.PlayBossPose(Phase == 2 ? secondAttackPose : attackPose);
        }

        internal void OnDamage()
        {
            if (!RealmSession.HasAuthority) return;
            if (encounter.Health.Depleted) { Cancel(); return; }
            if (Phase != 1 || encounter.Health.Current * 2 > encounter.Health.Maximum) return;
            SetPhase(2);
            Cancel();
            readyAt = Time.time + .7f;
        }

        internal void SetPhase(byte phase)
        {
            if (phase == Phase) return;
            Phase = phase;
            if (secondForm && encounter.State != CorruptionState.Purified)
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
                player.ReceiveHit(damage + (Phase == 2 ? 4 : 0));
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
            ring.startWidth = ring.endWidth = Phase == 2 ? .14f : .10f;
            ring.enabled = true;
            for (int i = 0; i < ring.positionCount; i++)
            {
                float angle = i * (2f * Mathf.PI / ring.positionCount);
                ring.SetPosition(i, position + new Vector3(Mathf.Cos(angle) * WarningRadius, .11f, Mathf.Sin(angle) * WarningRadius));
            }
        }
    }
}
