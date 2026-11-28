using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HoraAventura
{
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class RealmPlayer : MonoBehaviour
    {
        [Serializable]
        private sealed class Character
        {
            public string label;
            public Transform spawn;
            public GameObject prefab;
            public RuntimeAnimatorController controller;
            public bool splitJump;
            public bool proceduralJump;
        }

        [SerializeField] private string realmName;
        [SerializeField] private Character[] characters;
        [SerializeField] private Transform presentation;
        [SerializeField] private ThirdPersonCamera orbitCamera;
        [SerializeField] private RealmPortal[] portals;
        [SerializeField] private LayerMask interactionMask;
        [SerializeField] private LayerMask visibilityMask = 1;
        [SerializeField] private float voidHeight;

        private static int chosen;
        private PlayerMotor motor;
        private Animator animator;
        private InputActionAsset localControls;
        private InputAction move, mouse, orbit, aim, sprint, jump, dodge, interact, reset;
        private InputAction[] select;
        private InputAction basic, special, ability, ultimate;
        private PlayerCombat combat;
        private readonly Collider[] nearby = new Collider[12];
        private WorldInteractable target;
        private float nextTargetRefresh;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSelection() => chosen = 0;

        private void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            combat = GetComponent<PlayerCombat>();
            var controls = Resources.Load<InputActionAsset>("RealmControls");
            if (!controls)
            {
                Debug.LogError("No se pudo cargar RealmControls.", this);
                enabled = false;
                return;
            }

            localControls = Instantiate(controls);
            var map = localControls.FindActionMap("Personaje", true);
            move = map.FindAction("Move");
            mouse = map.FindAction("MouseLook");
            orbit = map.FindAction("Orbit");
            aim = map.FindAction("Aim");
            sprint = map.FindAction("Sprint");
            jump = map.FindAction("Jump");
            dodge = map.FindAction("Dodge");
            interact = map.FindAction("Interact");
            reset = map.FindAction("Reset");
            basic = map.FindAction("Basic");
            special = map.FindAction("Special");
            ability = map.FindAction("Ability");
            ultimate = map.FindAction("Ultimate");
            select = new InputAction[characters.Length];
            for (int i = 0; i < select.Length; i++)
                select[i] = map.FindAction($"Character{i + 1}");
            LoadCharacter(chosen);
        }

        private void OnEnable() => localControls.Enable();
        private void OnDisable() { if (localControls) localControls.Disable(); }
        private void OnDestroy() => Destroy(localControls);

        private void Update()
        {
            for (int i = 0; i < select.Length; i++)
            {
                if (i == chosen || !select[i].WasPressedThisFrame()) continue;
                LoadCharacter(i);
                break;
            }

            if (reset.WasPressedThisFrame() || transform.position.y < voidHeight)
                Place();

            var mouseDelta = aim.IsPressed() ? mouse.ReadValue<Vector2>() : Vector2.zero;
            orbitCamera.Orbit(mouseDelta, orbit.ReadValue<Vector2>(), Time.deltaTime);
            motor.Step(move.ReadValue<Vector2>(), orbitCamera.Yaw, sprint.IsPressed(),
                jump.WasPressedThisFrame(), dodge.WasPressedThisFrame(), Time.deltaTime);

            if (combat)
            {
                combat.Tick(Time.deltaTime);
                if (basic.WasPressedThisFrame()) combat.TryCommand(CombatCommand.Basic);
                else if (special.WasPressedThisFrame()) combat.TryCommand(CombatCommand.Special);
                else if (ability.WasPressedThisFrame()) combat.TryCommand(CombatCommand.Ability);
                else if (ultimate.WasPressedThisFrame()) combat.TryCommand(CombatCommand.Ultimate);
            }

            if (interact.WasPressedThisFrame() && (!combat || !combat.Health.Depleted))
            {
                RefreshTarget();
                if (target) target.Interact(gameObject);
            }
            else if (Time.unscaledTime >= nextTargetRefresh)
                RefreshTarget();
        }

        private void LoadCharacter(int index)
        {
            if (animator)
            {
                var previous = presentation.GetChild(0).gameObject;
                previous.SetActive(false);
                previous.transform.SetParent(null);
                Destroy(previous);
            }
            chosen = index;
            var entry = characters[chosen];
            var visual = Instantiate(entry.prefab, presentation);
            animator = visual.GetComponentInChildren<Animator>();
            animator.runtimeAnimatorController = entry.controller;
            Place();
        }

        private void Place()
        {
            var entry = characters[chosen];
            presentation.localRotation = Quaternion.identity;
            motor.Place(entry.spawn, animator, presentation, entry.splitJump, entry.proceduralJump);
            if (combat) combat.Equip(chosen);
            orbitCamera.Snap(entry.spawn.eulerAngles.y);
            target = null;
            nextTargetRefresh = 0f;
        }

        private void RefreshTarget()
        {
            nextTargetRefresh = Time.unscaledTime + .12f;
            target = null;
            var origin = transform.position + Vector3.up * .9f;
            const float range = 2.75f;
            float best = range * range;
            int count = Physics.OverlapSphereNonAlloc(origin, range, nearby, interactionMask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var collider = nearby[i];
                var candidate = collider.GetComponentInParent<WorldInteractable>();
                if (!candidate || !candidate.isActiveAndEnabled || !candidate.CanInteract) continue;
                var point = collider.ClosestPoint(origin);
                float distance = (point - origin).sqrMagnitude;
                if (distance >= best || Physics.Linecast(origin, point, visibilityMask, QueryTriggerInteraction.Ignore)) continue;
                best = distance;
                target = candidate;
            }
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16, 16, 390, combat ? 206 : 170), GUI.skin.box);
            GUILayout.Label($"{realmName} · {characters[chosen].label}");
            GUILayout.Label("WASD mover  ·  Mayús correr  ·  Espacio saltar  ·  Ctrl esquivar");
            GUILayout.Label("Ratón derecho + mover / flechas cámara  ·  1–5 personaje  ·  R volver");
            foreach (var portal in portals)
            {
                var delta = portal.transform.position - transform.position;
                var local = Quaternion.AngleAxis(-orbitCamera.Yaw, Vector3.up) * delta;
                float bearing = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                string direction = Mathf.Abs(bearing) < 35f ? "↑" : Mathf.Abs(bearing) > 145f ? "↓" : bearing < 0f ? "←" : "→";
                GUILayout.Label($"{direction} {portal.DestinationName} · {new Vector2(delta.x, delta.z).magnitude:0} m");
            }
            if (combat)
            {
                GUILayout.Label($"Salud {combat.Health.Current}/{combat.Health.Maximum} · {combat.Action}");
                GUILayout.Label($"Clic izq. básico/ combo · Q especial {combat.Remaining(CombatCommand.Special):0.0}");
                GUILayout.Label($"F habilidad {combat.Remaining(CombatCommand.Ability):0.0} · G definitiva {combat.Remaining(CombatCommand.Ultimate):0.0}");
            }
            if (target) GUILayout.Label($"E / X (mando) · {target.InteractionLabel}");
            GUILayout.EndArea();
            QuestCampaign.Current.DrawJournal();
        }
    }
}
