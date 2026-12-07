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
        [SerializeField] private string[] attackClips;
        private int attackIndex;
        private float stageUntil;
        [SerializeField] private AnimationClip hurtClip;
        private Animator animator;
        private float attackAt, readyAt, poseUntil;
        private PlayerCombat windupTarget;
        private float slowUntil, burnAt;
        private Color burnColor;
        internal float SpeedMultiplier => Time.time < slowUntil ? .60f : 1f;
        internal void Slow() => slowUntil = Time.time + 2f;
        internal void Burn(Color color) { if (burnAt == 0) { burnColor = color; burnAt = Time.time + 1f; } }

        private void Update()
        {
            if (!RealmSession.HasAuthority || burnAt == 0 || Time.time < burnAt) return;
            burnAt = 0;
            TakeStrike(6,burnColor);
        }

        internal void ResetRiftHealth(int maximum)
        {
            CancelAttack();
            attackAt = readyAt = poseUntil = stageUntil = slowUntil = burnAt = 0;
            State = CorruptionState.Corrupted;
            Health.SetMaximum(maximum,true);
        }

        public RealmBoss Boss { get; private set; }
        internal Animator CurrentAnimator => animator;
        public CombatHealth Health { get; private set; }
        public CorruptionState State { get; private set; }
        public bool WindingUp => Boss ? Boss.TelegraphActive : windupTarget;
        public bool HoldsPose => Time.time < poseUntil;
        public Animator PurifiedAnimator => purifiedModel.GetComponentInChildren<Animator>();
        public Vector3 AimPoint => corruptedModel.transform.position + Vector3.up * .8f;

        private void Awake()
        {
            Boss = GetComponent<RealmBoss>();
            Health = GetComponent<CombatHealth>();
            animator = corruptedModel.GetComponentInChildren<Animator>();
        }

        public bool InRange(PlayerCombat target) => target && target.Health && !target.Health.Depleted &&
            (target.transform.position - transform.position).sqrMagnitude <= (Boss ? Boss.Reach * Boss.Reach : 2.35f * 2.35f) &&
            !Physics.Linecast(AimPoint, target.transform.position + Vector3.up * .8f, 1, QueryTriggerInteraction.Ignore);

        public void TickAttack(PlayerCombat target)
        {
            if (!RealmSession.HasAuthority || State != CorruptionState.Corrupted) return;
            if (Boss) { Boss.Tick(target); return; }
            if (windupTarget)
            {
                if (Time.time < attackAt) return;
                if (target == windupTarget && InRange(target)) target.ReceiveHit(12);
                windupTarget = null;
            }
            if (Time.time < readyAt || Time.time < stageUntil || !InRange(target)) return;
            var direction = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            if (direction.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(direction);
            windupTarget = target;
            attackAt = Time.time + .64f;
            readyAt = Time.time + 1.85f;
            poseUntil = attackAt + .23f;
            string state = NextAttackPose(null);
            if (state != null) PlayBossPose(state);
            else Play(attackClip, .09f);
            effects.Burst(transform.position + Vector3.up * .32f, new Color(1f, .64f, .26f), 13);
        }

        private float ritualImpact;
        internal void TickRitualAttack(FractureRift arena)
        {
            if (ritualImpact > 0f)
            {
                if (Time.time < ritualImpact) return;
                ritualImpact = 0f;
                if (RitualInRange(arena)) arena.DamageDefender(7);
            }
            if (Time.time < readyAt || !RitualInRange(arena)) return;
            var direction = Vector3.ProjectOnPlane(arena.DefenderPosition - transform.position, Vector3.up);
            if (direction.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(direction);
            ritualImpact = Time.time + .64f;
            readyAt = Time.time + 1.85f;
            poseUntil = ritualImpact + .23f;
            string pose = NextAttackPose(null);
            if (pose != null) PlayBossPose(pose);
            else Play(attackClip, .09f);
            effects.Burst(transform.position + Vector3.up * .32f, new Color(1f, .64f, .26f), 13);
        }

        private bool RitualInRange(FractureRift arena) => Vector3.Distance(arena.DefenderPosition, transform.position) < 2.4f &&
            !Physics.Linecast(AimPoint, arena.DefenderPosition + Vector3.up * .8f, 1, QueryTriggerInteraction.Ignore);

        public void CancelAttack()
        {
            windupTarget = null;
            ritualImpact = 0f;
            if (Boss) Boss.Cancel();
        }

        internal void SwitchCorruptedVisual(GameObject model)
        {
            corruptedModel.SetActive(false);
            corruptedModel = model;
            corruptedModel.SetActive(true);
            animator = corruptedModel.GetComponentInChildren<Animator>();
        }

        internal void PlayBossPose(string pose)
        {
            int hash = Animator.StringToHash(pose);
            if (animator.HasState(0, hash)) animator.CrossFadeInFixedTime(hash, .08f);
        }

        internal string NextAttackPose(string fallback)
        {
            if (attackClips == null || attackClips.Length < (fallback == null ? 1 : 2)) return fallback;
            if (fallback != null && attackIndex++ % 2 == 0) return fallback;
            int index = fallback == null ? attackIndex++ : attackIndex / 2 - 1;
            return attackClips[index % attackClips.Length];
        }

        internal void TransitionPose(string clip)
        {
            if (string.IsNullOrEmpty(clip)) return;
            stageUntil = poseUntil = Time.time + 1.05f;
            PlayBossPose(clip);
        }

        internal void ShowBossImpact(Vector3 center, Color tint) =>
            RealmSession.CombatEffect(CombatVisual.HeavyHit, center + Vector3.up * .55f, transform.eulerAngles.y, tint);

        public int TakeStrike(int damage, Color tint, bool authoredVisual = false)
        {
            if (!RealmSession.HasAuthority || State != CorruptionState.Corrupted || damage <= 0) return 0;
            if (Boss)
            {
                if (FinalBattle.BlocksBoss(GetComponent<RealmNpc>().NpcId)) return 0;
                Boss.Begin();
                damage = Boss.LimitPhaseDamage(damage);
            }
            int oldHealth = Health.Current;
            if (!Health.Damage(damage)) return 0;
            int dealt = oldHealth - Health.Current;
            if (Boss) Boss.OnDamage();
            else CancelAttack();
            readyAt = Time.time + 1.25f;
            if (!authoredVisual) RealmSession.CombatEffect(CombatVisual.Hit, AimPoint, transform.eulerAngles.y, tint);
            if (Health.Depleted)
            {
                State = CorruptionState.Weakened;
                poseUntil = 0f;
                return dealt;
            }

            if (Time.time >= stageUntil) Play(hurtClip, .06f);
            if (!Boss || !Boss.TelegraphActive) poseUntil = Mathf.Max(poseUntil, Time.time + .32f);
            return dealt;
        }

        public void Purify(bool showEffects = true)
        {
            if (!RealmSession.HasAuthority || State == CorruptionState.Purified) return;
            State = CorruptionState.Purified;
            if (Boss) Boss.Cancel();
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
            if (Boss)
            {

                Boss.ApplyWarning(frame.windup && !purified, frame.warning);
            }
            Health.SetMaximum(frame.maximum, false);
            Health.ApplyReplica(frame.health);
        }

        private void Play(AnimationClip clip, float fade)
        {
            if (clip) animator.CrossFadeInFixedTime(Animator.StringToHash("Base Layer." + clip.name), fade);
        }
    }
}
