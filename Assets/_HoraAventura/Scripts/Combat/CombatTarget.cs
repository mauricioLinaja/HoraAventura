using UnityEngine;

namespace HoraAventura
{
    public enum CorruptionState { Corrupted, Weakened, Purified }

    [RequireComponent(typeof(CombatHealth))]
    public sealed class CombatTarget : MonoBehaviour
    {
        [SerializeField] private GameObject corruptedModel;
        [SerializeField] private GameObject purifiedModel;
        [SerializeField] private CombatEffects effects;
        [SerializeField] private AnimationClip attackClip;
        [SerializeField] private AnimationClip hurtClip;
        private Animator animator;
        private float attackAt, readyAt, poseUntil;
        private PlayerCombat windupTarget;

        public CombatHealth Health { get; private set; }
        public CorruptionState State { get; private set; }
        public bool WindingUp => windupTarget;
        public bool HoldsPose => Time.time < poseUntil;
        public Animator PurifiedAnimator => purifiedModel.GetComponentInChildren<Animator>();
        public Vector3 AimPoint => corruptedModel.transform.position + Vector3.up * .8f;

        private void Awake()
        {
            Health = GetComponent<CombatHealth>();
            animator = corruptedModel.GetComponentInChildren<Animator>();
        }

        public bool InRange(PlayerCombat target) => target && target.Health && !target.Health.Depleted &&
            (target.transform.position - transform.position).sqrMagnitude <= 2.35f * 2.35f &&
            !Physics.Linecast(AimPoint, target.transform.position + Vector3.up * .8f, 1, QueryTriggerInteraction.Ignore);

        public void TickAttack(PlayerCombat target)
        {
            if (!RealmSession.HasAuthority || State != CorruptionState.Corrupted) return;
            if (windupTarget)
            {
                if (Time.time < attackAt) return;
                if (target == windupTarget && InRange(target)) target.ReceiveHit(12);
                windupTarget = null;
            }
            if (Time.time < readyAt || !InRange(target)) return;
            var direction = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            if (direction.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(direction);
            windupTarget = target;
            attackAt = Time.time + .64f;
            readyAt = Time.time + 1.85f;
            poseUntil = attackAt + .23f;
            Play(attackClip, .09f);
            effects.Burst(transform.position + Vector3.up * .32f, new Color(1f, .64f, .26f), 13);
        }

        public void CancelAttack() => windupTarget = null;

        public void TakeStrike(int damage, Color tint)
        {
            if (!RealmSession.HasAuthority || State != CorruptionState.Corrupted || !Health.Damage(damage)) return;
            CancelAttack();
            readyAt = Time.time + 1.25f;
            effects.Burst(AimPoint, tint, 8);
            if (Health.Depleted)
            {
                State = CorruptionState.Weakened;
                poseUntil = 0f;
                return;
            }

            Play(hurtClip, .06f);
            poseUntil = Time.time + .32f;
        }

        public void Purify(bool showEffects = true)
        {
            if (!RealmSession.HasAuthority || State == CorruptionState.Purified) return;
            State = CorruptionState.Purified;
            corruptedModel.SetActive(false);
            purifiedModel.SetActive(true);
            if (showEffects) effects.Burst(purifiedModel.transform.position + Vector3.up * .8f, new Color(.47f, 1f, .82f), 19);
        }

        internal void ApplyReplica(NpcFrame frame, bool purified)
        {
            var next = purified ? CorruptionState.Purified : (NpcState)frame.state == NpcState.Weakened
                ? CorruptionState.Weakened : CorruptionState.Corrupted;
            if (next != State)
            {
                bool rescued = next == CorruptionState.Purified;
                corruptedModel.SetActive(!rescued);
                purifiedModel.SetActive(rescued);
                if (rescued) effects.Burst(purifiedModel.transform.position + Vector3.up * .8f, Color.cyan, 19);
            }
            State = next;
            Health.ApplyReplica(frame.health);
        }

        private void Play(AnimationClip clip, float fade)
        {
            if (clip) animator.CrossFadeInFixedTime(Animator.StringToHash("Base Layer." + clip.name), fade);
        }
    }
}
