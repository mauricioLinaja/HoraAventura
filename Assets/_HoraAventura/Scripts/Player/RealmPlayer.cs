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
        [SerializeField] private Transform soloSpawn;
        private Transform ActiveSpawn => !RealmSession.InRoom && soloSpawn ? soloSpawn : characters[characterIndex].spawn;
        [SerializeField] private Character[] characters;
        [SerializeField] private Transform presentation;
        [SerializeField] private ThirdPersonCamera orbitCamera;
        [SerializeField] private RealmPortal[] portals;
        [SerializeField] private LayerMask interactionMask;
        [SerializeField] private LayerMask visibilityMask = 1;
        [SerializeField] private float voidHeight;

        private static int chosen;
        private int characterIndex;
        private int replicatedPose;
        private bool localActor;
        private bool authority;
        private bool hasFrame;
        private PlayerFrame replica;
        internal PlayerCombat Combat => combat;
        internal Transform Presentation => presentation;
        internal int CharacterIndex => characterIndex;
        internal Animator VisualAnimator => animator;
        internal PlayerFrame CurrentFrame => authority ? CaptureFrame() : replica;

        private PlayerMotor motor;
        private float energy = 3f;
        private int charges = 3;
        private bool energyChanged;
        public HeroProgress Progress => QuestCampaign.Current.Progress(characterIndex);
        public float DodgeEnergy => authority ? energy : replica.energy;
        public int HealingCharges => authority ? charges : replica.charges;
        public int MaximumHealth => authority ? combat.Health.Maximum : replica.maxHealth;
        public int CurrentHealth => CurrentFrame.health;
        public const int EnergySegments = 3;
        public float UltimateCharge => combat.UltimateCharge(ultimateRemaining: CurrentFrame.ultimate);
        internal void RefillSupplies()
        {
            if (!RealmSession.HasAuthority) return;
            if (QuestCampaign.Current.SetSupplies(characterIndex,3,3))
            {
                charges = 3;
                energy = 3;
                energyChanged = false;
            }
        }

        internal void TravelToBeacon(Vector3 position)
        {
            if (!RealmSession.HasAuthority || !authority) return;
            if (!UnityEngine.AI.NavMesh.SamplePosition(position, out var floor, 2.5f, UnityEngine.AI.NavMesh.AllAreas)) return;
            motor.Relocate(floor.position + Vector3.up * .08f);
        }
        private Animator animator;
        private InputActionAsset localControls;
        private InputAction move, mouse, orbit, aim, sprint, jump, dodge, interact, reset;
        private InputAction[] select;
        private InputAction basic, special, ability, ultimate, celebrate, heal;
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
            if (RealmSession.InRoom) return;
            authority = localActor = true;
            LoadCharacter(chosen, true);
            SetupInput();
        }

        private void SetupInput()
        {
            if (localControls) return;
            var controls = Resources.Load<InputActionAsset>("RealmControls");
            if (!controls)
            {
                Debug.LogError("No se pudo cargar RealmControls.", this);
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
            celebrate = map.FindAction("Celebrate");
            heal = map.FindAction("Heal");
            select = new InputAction[characters.Length];
            for (int i = 0; i < select.Length; i++)
                select[i] = map.FindAction($"Character{i + 1}");
            localControls.Enable();
        }

        private void OnEnable() { if (localControls) localControls.Enable(); }
        private void OnDisable() { if (localControls) localControls.Disable(); }
        private void OnDestroy() => Destroy(localControls);

        internal void ConfigureOnline(int slot, bool isLocal, bool canSimulate)
        {
            localActor = isLocal;
            authority = canSimulate;
            LoadCharacter(slot, canSimulate);
            if (!isLocal) return;
            orbitCamera.Follow(transform);
            orbitCamera.Snap(characters[slot].spawn.eulerAngles.y);
            SetupInput();
        }

        internal RealmInput ReadFrame()
        {
            if (FinalBattle.LocksControls) return default;
            if (!localControls) return default;
            var mouseDelta = aim.IsPressed() ? mouse.ReadValue<Vector2>() : Vector2.zero;
            orbitCamera.Orbit(mouseDelta, orbit.ReadValue<Vector2>(), Time.deltaTime);
            var frame = new RealmInput { Move = move.ReadValue<Vector2>(), Yaw = orbitCamera.Yaw };
            if (sprint.IsPressed()) frame.Buttons |= PlayerButtons.Sprint;
            if (jump.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Jump;
            if (dodge.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Dodge;
            if (reset.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Reset;
            if (basic.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Basic;
            if (special.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Special;
            if (ability.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Ability;
            if (ultimate.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Ultimate;
            if (interact.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Interact;
            if (celebrate != null && celebrate.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Celebrate;
            if (heal != null && heal.WasPressedThisFrame()) frame.Buttons |= PlayerButtons.Heal;
            return frame;
        }

        private void Update()
        {
            if (RealmSession.InRoom)
            {
                if (!authority && hasFrame)
                {
                    float blend = 1f - Mathf.Exp(-20f * Time.deltaTime);
                    transform.position = Vector3.Lerp(transform.position, replica.motion.position, blend);
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0,replica.motion.yaw,0), blend);
                    presentation.localRotation = Quaternion.Euler(replica.motion.pitch, 0, 0);
                }
                if (localActor && Time.unscaledTime >= nextTargetRefresh) RefreshTarget();
                return;
            }
            if (!localControls) return;
            for (int i = 0; i < select.Length; i++)
            {
                if (i == chosen || !select[i].WasPressedThisFrame()) continue;
                LoadCharacter(i, true);
                break;
            }

            Simulate(ReadFrame(), Time.deltaTime);
        }

        internal void Simulate(RealmInput input, float dt)
        {
            if (!authority) return;
            if (FinalBattle.LocksControls) input = default;
            if ((input.Pressed(PlayerButtons.Reset) && (!RealmSession.InRoom || (combat.Health.Depleted && !combat.IsDowned))) ||
                transform.position.y < voidHeight)
                Place(true);

            var progress = Progress;
            combat.Health.SetMaximum(progress.MaximumHealth, false);
            float chargeTime = progress.Has(OooRelic.PenguinBoots) ? 1.8f : 2.6f;
            energy = Mathf.Min(3f, energy + dt / chargeTime);
            if (energyChanged && energy >= 3f && QuestCampaign.Current.SetSupplies(characterIndex, charges, 3f))
                energyChanged = false;
            bool dodge = input.Pressed(PlayerButtons.Dodge) && motor.CanDodge && !combat.Locked && energy >= 1f;
            if (dodge)
            {
                dodge = QuestCampaign.Current.SetSupplies(characterIndex, charges, energy - 1f);
                if (dodge) { energy -= 1f; energyChanged = true; }
            }
            if (input.Pressed(PlayerButtons.Heal) && charges > 0 && !combat.Health.Depleted &&
                combat.Health.Current < combat.Health.Maximum && QuestCampaign.Current.SetSupplies(characterIndex, charges - 1, energy))
            {
                charges--;
                combat.Health.Recover(35);
            }

            motor.Step(input.Move, input.Yaw, input.Pressed(PlayerButtons.Sprint),
                input.Pressed(PlayerButtons.Jump), dodge, dt, progress.Has(OooRelic.ElasticGlove) ? 1.12f : 1f);
            combat.Tick(dt);
            if (input.Pressed(PlayerButtons.Celebrate)) combat.Celebrate();
            if (input.Pressed(PlayerButtons.Basic)) combat.TryCommand(CombatCommand.Basic);
            else if (input.Pressed(PlayerButtons.Special)) combat.TryCommand(CombatCommand.Special);
            else if (input.Pressed(PlayerButtons.Ability)) combat.TryCommand(CombatCommand.Ability);
            else if (input.Pressed(PlayerButtons.Ultimate)) combat.TryCommand(CombatCommand.Ultimate);

            if (input.Pressed(PlayerButtons.Interact) && !combat.Health.Depleted)
            {
                RefreshTarget();
                if (!combat.TryHelpAlly() && target) target.Interact(gameObject);
            }
            else if (localActor && Time.unscaledTime >= nextTargetRefresh)
                RefreshTarget();
        }

        internal PlayerFrame CaptureFrame()
        {
            var frame = new PlayerFrame
            {
                slot = characterIndex,
                health = combat.Health.Current,
                downed = combat.IsDowned,
                maxHealth = combat.Health.Maximum,
                energy = energy, charges = charges,
                action = combat.Action,
                special = combat.Remaining(CombatCommand.Special),
                ability = combat.Remaining(CombatCommand.Ability),
                ultimate = combat.Remaining(CombatCommand.Ultimate),
                motion = new MotionFrame
                {
                    position = transform.position, yaw = transform.eulerAngles.y, pitch = presentation.localEulerAngles.x
                }
            };
            RealmAnimation.Capture(animator, ref frame.motion);
            return frame;
        }

        internal void ApplyFrame(PlayerFrame frame)
        {
            replica = frame;
            var health = combat.GetComponent<CombatHealth>();
            health.SetMaximum(frame.maxHealth, false);
            health.ApplyReplica(frame.health);
            combat.ApplyDowned(frame.downed);
            if (!hasFrame || (transform.position-frame.motion.position).sqrMagnitude > 64f) transform.SetPositionAndRotation(frame.motion.position, Quaternion.Euler(0,frame.motion.yaw,0));
            hasFrame = true;
            RealmAnimation.Apply(animator, frame.motion, ref replicatedPose);
        }

        private void LoadCharacter(int index, bool enablePhysics)
        {
            if (animator)
            {
                var previous = presentation.GetChild(0).gameObject;
                previous.SetActive(false);
                previous.transform.SetParent(null);
                Destroy(previous);
            }
            if (!RealmSession.InRoom) chosen = index;
            characterIndex = index;
            var entry = characters[index];
            var visual = Instantiate(entry.prefab, presentation);
            animator = visual.GetComponentInChildren<Animator>();
            animator.runtimeAnimatorController = entry.controller;
            Place(enablePhysics);
        }

        private void Place(bool enablePhysics)
        {
            var entry = characters[characterIndex];
            presentation.localRotation = Quaternion.identity;
            if (enablePhysics)
            {
                motor.Place(ActiveSpawn, animator, presentation, entry.splitJump, entry.proceduralJump);
                var progress = Progress;
                charges = progress.Charges;
                energy = progress.Energy;
                energyChanged = energy < 3f;
                combat.Equip(characterIndex);
            }
            else
            {
                GetComponent<CharacterController>().enabled = false;
                transform.SetPositionAndRotation(entry.spawn.position, entry.spawn.rotation);
            }
            if (localActor) orbitCamera.Snap(ActiveSpawn.eulerAngles.y);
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

        private bool NearbyDowned()
        {
            foreach (var actor in PlayerCombat.ActivePlayers)
                if (actor != combat && actor.IsDowned &&
                    (actor.transform.position - transform.position).sqrMagnitude <= 2.8f * 2.8f) return true;
            return false;
        }

        private void OnGUI()
        {
            if (!localActor || !animator) return;
            GUILayout.BeginArea(new Rect(16, 16, 390, combat ? 206 : 170), GUI.skin.box);
            var streamer = orbitCamera.GetComponent<RegionalStreamer>();
            GUILayout.Label($"{(streamer ? streamer.CurrentRealm : realmName)} · {characters[characterIndex].label}");
            GUILayout.Label("WASD mover  ·  Mayús correr  ·  Espacio saltar  ·  Ctrl esquivar");
            GUILayout.Label("Ratón derecho / flechas cámara  ·  R reaparecer");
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
                var status = authority ? CaptureFrame() : replica;
                GUILayout.Label($"Salud {status.health}/{status.maxHealth} · {status.action}");
                GUILayout.Label($"Niv. {Progress.Level} · XP {Progress.CurrentLevelExperience}/100 · H curar x{HealingCharges} · Energía {DodgeEnergy:0.0}/3");
                GUILayout.Label($"Clic izq. básico/ combo · Q especial {status.special:0.0}");
                GUILayout.Label($"F habilidad {status.ability:0.0} · G definitiva {status.ultimate:0.0}");
            }
            if (NearbyDowned()) GUILayout.Label("E / X (mando) · Reanimar compañero");
            else if (target) GUILayout.Label($"E / X (mando) · {target.InteractionLabel}");
            GUILayout.EndArea();
            QuestCampaign.Current.DrawJournal();
        }
    }
}
