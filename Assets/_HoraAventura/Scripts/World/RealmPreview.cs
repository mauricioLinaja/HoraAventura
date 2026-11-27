using UnityEngine;
using UnityEngine.InputSystem;

namespace HoraAventura
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class RealmPreview : MonoBehaviour
    {
        [SerializeField] private string realmName;
        [SerializeField] private Transform spawn;
        [SerializeField] private Camera followCamera;
        [SerializeField] private RealmPortal[] portals;
        [SerializeField] private float voidHeight;
        private CharacterController controller;
        private float verticalSpeed;
        private float yaw;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            yaw = transform.eulerAngles.y;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (transform.position.y < voidHeight || (keyboard != null && keyboard.rKey.wasPressedThisFrame))
            {
                controller.enabled = false;
                transform.position = spawn.position;
                controller.enabled = true;
                verticalSpeed = 0;
            }

            var input = Vector2.zero;
            if (keyboard != null)
            {
                input.x = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
                input.y = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
                yaw += ((keyboard.eKey.isPressed ? 1 : 0) - (keyboard.qKey.isPressed ? 1 : 0)) * 95f * Time.deltaTime;
            }

            var direction = Quaternion.Euler(0, yaw, 0) * new Vector3(input.x, 0, input.y).normalized;
            verticalSpeed = controller.isGrounded ? -2f : verticalSpeed + Physics.gravity.y * Time.deltaTime;
            controller.Move((direction * 5f + Vector3.up * verticalSpeed) * Time.deltaTime);
        }

        private void LateUpdate()
        {
            var focus = transform.position + Vector3.up * 1.35f;
            var offset = Quaternion.Euler(0, yaw, 0) * new Vector3(0, 3.4f, -6.5f);
            var distance = offset.magnitude;
            if (Physics.SphereCast(focus, .18f, offset / distance, out var hit, distance,
                    Physics.DefaultRaycastLayers & ~(1 << 2), QueryTriggerInteraction.Ignore))
                offset = offset.normalized * Mathf.Max(.4f, hit.distance - .15f);

            followCamera.transform.position = focus + offset;
            followCamera.transform.LookAt(focus);
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16, 16, 312, 135), GUI.skin.box);
            GUILayout.Label(realmName);
            GUILayout.Label("WASD caminar · Q / E girar cámara · R volver");
            foreach (var portal in portals)
            {
                var delta = portal.transform.position - transform.position;
                var relative = Quaternion.Euler(0, -yaw, 0) * delta;
                var bearing = Mathf.Atan2(relative.x, relative.z) * Mathf.Rad2Deg;
                var direction = Mathf.Abs(bearing) < 35 ? "↑" : Mathf.Abs(bearing) > 145 ? "↓" : bearing < 0 ? "←" : "→";
                GUILayout.Label($"{direction} {portal.DestinationName} · {new Vector2(delta.x, delta.z).magnitude:0} m");
            }
            GUILayout.EndArea();
        }
    }
}
