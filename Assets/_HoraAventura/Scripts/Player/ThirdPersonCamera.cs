using UnityEngine;

namespace HoraAventura
{
    [RequireComponent(typeof(Camera))]
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private LayerMask obstructionMask = 1;
        [SerializeField] private float distance = 4.5f;
        [SerializeField] private float collisionRadius = .25f;

        private float impactUntil;
        internal void ImpactShake() => impactUntil = Time.unscaledTime + .07f;

        private float requestedYaw;
        private float requestedPitch;
        private float pitch;
        private float yawVelocity;
        private float pitchVelocity;
        private float extent;
        private float extentVelocity;
        private float pivotY;
        private float pivotVelocity;
        private float propDistanceRefresh;

        public float Yaw { get; private set; }
        public void Follow(Transform actor) => target = actor;

        public void Snap(float heading)
        {
            requestedYaw = Yaw = heading;
            requestedPitch = pitch = 15f;
            yawVelocity = pitchVelocity = extentVelocity = pivotVelocity = 0f;
            extent = distance;
            pivotY = target.position.y + 1.38f;
            PlaceCamera(0f);
        }

        public void Orbit(Vector2 mouse, Vector2 stick, float dt)
        {
            requestedYaw = Mathf.Repeat(requestedYaw + mouse.x * .17f + stick.x * 115f * dt, 360f);
            requestedPitch = Mathf.Clamp(requestedPitch - mouse.y * .15f - stick.y * 85f * dt, -10f, 65f);
            Yaw = Mathf.SmoothDampAngle(Yaw, requestedYaw, ref yawVelocity, .065f, Mathf.Infinity, dt);
            pitch = Mathf.SmoothDamp(pitch, requestedPitch, ref pitchVelocity, .07f, Mathf.Infinity, dt);
        }

        private void LateUpdate()
        {
            PlaceCamera(Time.deltaTime);
            if (!target) return;
            bool refreshProps = Time.unscaledTime >= propDistanceRefresh;
            if (refreshProps) propDistanceRefresh = Time.unscaledTime + .23f;
            FracturedPropVisual.Tick(target.position, refreshProps);
        }

        private void PlaceCamera(float dt)
        {
            if (!target) return;
            var currentPivot = target.position + Vector3.up * 1.38f;
            pivotY = dt > 0f ? Mathf.SmoothDamp(pivotY, currentPivot.y, ref pivotVelocity, .095f, Mathf.Infinity, dt) : currentPivot.y;
            var pivot = new Vector3(currentPivot.x, Mathf.Clamp(pivotY, currentPivot.y - .4f, currentPivot.y + .4f), currentPivot.z);
            if (Physics.CheckSphere(pivot, collisionRadius, obstructionMask, QueryTriggerInteraction.Ignore))
                pivot = currentPivot;
            var rotation = Quaternion.Euler(pitch, Yaw, 0f);
            var back = rotation * Vector3.back;
            float limit = distance;
            if (Physics.SphereCast(pivot, collisionRadius, back, out var hit, distance, obstructionMask, QueryTriggerInteraction.Ignore))
                limit = Mathf.Max(0f, hit.distance - .065f);

            if (limit < extent || dt <= 0f)
            {
                extent = limit;
                extentVelocity = 0f;
            }
            else
            {
                extent = Mathf.Min(limit, Mathf.SmoothDamp(extent, limit, ref extentVelocity, .20f, Mathf.Infinity, dt));
            }

            float impulse = Mathf.Clamp01((impactUntil - Time.unscaledTime) / .07f);
            Vector3 shake = rotation * Vector3.right * (Mathf.Sin(impulse * 11f) * impulse * .095f);
            transform.SetPositionAndRotation(pivot + back * extent + shake, rotation);
        }
    }
}
