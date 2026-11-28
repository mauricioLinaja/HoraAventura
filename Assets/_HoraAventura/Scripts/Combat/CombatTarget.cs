using UnityEngine;

namespace HoraAventura
{
    public enum CorruptionState { Corrupted, Weakened, Purified }

    [RequireComponent(typeof(CombatHealth))]
    public sealed class CombatTarget : WorldInteractable
    {
        [SerializeField] private string creatureName;
        [SerializeField] private GameObject corruptedModel;
        [SerializeField] private GameObject purifiedModel;
        [SerializeField] private CombatEffects effects;
        [SerializeField] private PlayerCombat opponent;
        [SerializeField] private AnimationClip attackClip;
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip hurtClip;
        private Animator animator;
        private float attackAt, readyAt, restorePoseAt;
        private bool windingUp;
        public CombatHealth Health { get; private set; }
        public CorruptionState State { get; private set; }
        public override bool CanInteract => State == CorruptionState.Weakened;
        public override string InteractionLabel => "Purificar " + creatureName;

        private void Awake()
        {
            Health = GetComponent<CombatHealth>();
            animator = corruptedModel.GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            if (State != CorruptionState.Corrupted || opponent.Health == null || opponent.Health.Depleted) return;
            var offset = opponent.transform.position - transform.position;
            if (windingUp && Time.time >= attackAt)
            {
                windingUp = false;
                if (CanReach(offset)) opponent.ReceiveHit(12);
            }
            if (Time.time < readyAt || !CanReach(offset)) return;
            var planar = Vector3.ProjectOnPlane(offset, Vector3.up);
            if (planar.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(planar);
            windingUp = true;
            attackAt = Time.time + .64f;
            readyAt = Time.time + 1.85f;
            animator.CrossFadeInFixedTime(attackClip.name, .09f);
            restorePoseAt = attackAt + .23f;
            effects.Burst(transform.position + Vector3.up * .32f, new Color(1f, .64f, .26f), 13);
        }

        private void LateUpdate()
        {
            if (State != CorruptionState.Corrupted || restorePoseAt == 0f || Time.time < restorePoseAt) return;
            restorePoseAt = 0f;
            animator.CrossFadeInFixedTime(idleClip.name, .10f);
        }

        private bool CanReach(Vector3 offset) => offset.sqrMagnitude <= 2.35f * 2.35f &&
            !Physics.Linecast(transform.position + Vector3.up * .8f, opponent.transform.position + Vector3.up * .8f, 1, QueryTriggerInteraction.Ignore);

        public void TakeStrike(int damage, Color tint)
        {
            if (State != CorruptionState.Corrupted || !Health.Damage(damage)) return;
            windingUp = false;
            readyAt = Time.time + 1.25f;
            effects.Burst(transform.position + Vector3.up * .72f, tint, 8);
            if (!Health.Depleted)
            {
                animator.CrossFadeInFixedTime(hurtClip ? hurtClip.name : idleClip.name, .06f);
                restorePoseAt = Time.time + .32f;
                return;
            }
            State = CorruptionState.Weakened;
            animator.speed = 0f;
        }

        public override void Interact(GameObject actor)
        {
            if (!CanInteract || !actor.CompareTag("Player") ||
                (actor.transform.position - transform.position).sqrMagnitude > 3.15f * 3.15f)
                return;
            State = CorruptionState.Purified;
            corruptedModel.SetActive(false);
            purifiedModel.SetActive(true);
            effects.Burst(transform.position + Vector3.up * .8f, new Color(.47f, 1f, .82f), 19);
        }

        private void OnGUI()
        {
            if ((opponent.transform.position - transform.position).sqrMagnitude > 9f * 9f) return;
            GUILayout.BeginArea(new Rect(16, 235, 345, 66), GUI.skin.box);
            string status = State switch
            {
                CorruptionState.Purified => "Purificado",
                CorruptionState.Weakened => "Debilitado · E para purificar",
                _ => windingUp ? "Prepara un ataque" : $"Corrompido · {Health.Current}/{Health.Maximum}"
            };
            GUILayout.Label($"{creatureName} · {status}");
            GUILayout.EndArea();
        }
    }
}
