using UnityEngine;

namespace HoraAventura
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        private static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
        private static readonly int Run = Animator.StringToHash("Base Layer.Run");
        private static readonly int JumpStart = Animator.StringToHash("Base Layer.JumpStart");
        private static readonly int JumpAir = Animator.StringToHash("Base Layer.JumpAir");
        private static readonly int JumpLand = Animator.StringToHash("Base Layer.JumpLand");
        private static readonly int Dodge = Animator.StringToHash("Base Layer.Dodge");

        private CharacterController body;
        private Animator animator;
        private Transform presentation;
        private bool splitJump;
        private bool proceduralJump;
        private bool grounded;
        private Vector3 velocity;
        private Vector3 dodgeDirection;
        private float verticalSpeed;
        private float dodgeTime;
        private float dodgeCooldown;
        private float airborneTime;
        private float landTime;
        private int state;
        private bool combatPose;
        public bool OnGround => grounded;
        public bool IsDodging => dodgeTime > 0f;
        internal bool CanDodge => grounded && dodgeCooldown <= 0 && !combatPose;
        internal void Relocate(Vector3 position)
        {
            body.enabled = false;
            transform.position = position;
            body.enabled = true;
            velocity = Vector3.zero;
            verticalSpeed = 0;
        }

        internal bool SupportsPose(int pose) => animator && animator.HasState(0, pose);

        public void PlayCombatPose(int combatState)
        {
            combatPose = true;
            velocity = Vector3.zero;
            dodgeTime = 0f;
            presentation.localRotation = Quaternion.identity;
            animator.CrossFadeInFixedTime(combatState, .045f);
        }

        public void ReleaseCombatPose()
        {
            if (!combatPose) return;
            combatPose = false;
            state = -1;
        }


        public void Place(Transform spawn, Animator modelAnimator, Transform visual, bool hasJumpPhases, bool useProceduralJump)
        {
            body = GetComponent<CharacterController>();
            body.enabled = false;
            transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            body.enabled = true;
            animator = modelAnimator;
            animator.applyRootMotion = false;
            presentation = visual;
            splitJump = hasJumpPhases;
            proceduralJump = useProceduralJump;
            grounded = false;
            velocity = Vector3.zero;
            verticalSpeed = 0f;
            dodgeTime = dodgeCooldown = airborneTime = landTime = 0f;
            combatPose = false;
            state = Idle;
            animator.Play(state);
        }

        public void Step(Vector2 move, float cameraYaw, bool sprint, bool jump, bool dodge, float dt, float speed = 1f)
        {
            var desired = Quaternion.AngleAxis(cameraYaw, Vector3.up) *
                new Vector3(move.x, 0f, move.y);
            desired = Vector3.ClampMagnitude(desired, 1f);
            if (combatPose)
            {
                desired = Vector3.zero;
                jump = dodge = false;
            }
            bool hasDirection = desired.sqrMagnitude > .01f;
            dodgeCooldown = Mathf.Max(0f, dodgeCooldown - dt);
            landTime = Mathf.Max(0f, landTime - dt);

            bool jumped = jump && grounded && dodgeTime <= 0f;
            if (jumped)
            {
                verticalSpeed = Mathf.Sqrt(2f * 22f * 1.35f);
                airborneTime = 0f;
                landTime = 0f;
            }
            else if (dodge && grounded && dodgeCooldown <= 0f)
            {
                dodgeDirection = hasDirection ? desired.normalized : transform.forward;
                dodgeTime = .28f;
                dodgeCooldown = .56f;
            }

            bool dodging = dodgeTime > 0f;
            var heading = dodging ? dodgeDirection : desired;
            if (heading.sqrMagnitude > .01f)
            {
                var target = Quaternion.LookRotation(heading);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, (dodging ? 1440f : 720f) * dt);
            }

            velocity = dodging ? dodgeDirection * (9.2f * Mathf.Min(1f, dodgeTime / Mathf.Max(.0001f, dt))) :
                Vector3.MoveTowards(velocity, desired * (sprint ? 6.2f : 3.1f) * speed, (grounded ? 27f : 12f) * dt);
            verticalSpeed = grounded && !jumped ? -5f : Mathf.Max(-26f, verticalSpeed - 22f * dt);
            bool wasGrounded = grounded;
            var flags = body.Move((velocity + Vector3.up * verticalSpeed) * dt);
            if ((flags & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;
            grounded = (flags & CollisionFlags.Below) != 0;
            if (grounded)
            {
                if (!wasGrounded && airborneTime > .12f) landTime = .15f;
                airborneTime = 0f;
            }
            else
            {
                airborneTime += dt;
                landTime = 0f;
            }

            dodgeTime = Mathf.Max(0f, dodgeTime - dt);
            if (dodging && (dodgeTime <= 0f || (flags & CollisionFlags.Sides) != 0))
            {
                dodgeTime = 0f;
                velocity = Vector3.zero;
            }

            int next = dodging ? Dodge : !grounded
                ? (splitJump && airborneTime >= .14f ? JumpAir : JumpStart)
                : landTime > 0f && splitJump ? JumpLand
                : velocity.sqrMagnitude < .05f ? Idle : sprint && hasDirection ? Run : Walk;
            if (!combatPose && next != state)
            {
                state = next;
                animator.CrossFadeInFixedTime(state, state == Dodge ? .035f : .085f);
            }

            if (proceduralJump && !combatPose)
            {
                float pitch = !grounded ? Mathf.Clamp(-verticalSpeed * 3.1f, -19f, 19f) : 0f;
                presentation.localRotation = Quaternion.RotateTowards(
                    presentation.localRotation, Quaternion.Euler(pitch, 0f, 0f), 170f * dt);
            }
        }
    }
}
