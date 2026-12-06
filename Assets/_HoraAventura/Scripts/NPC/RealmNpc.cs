using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Unity.Profiling;

namespace HoraAventura
{
    public enum NpcState { Idle, Patrol, Talk, Interact, Flee, Alert, Combat, Corrupted, Weakened, Purified, Ally }

    [RequireComponent(typeof(NavMeshAgent), typeof(CapsuleCollider))]
    public sealed class RealmNpc : WorldInteractable
    {
        [Serializable]
        private struct Poses
        {
            public string idle, move, talk, interact, flee, alert, weakened;
        }

        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string speech;
        [SerializeField] private Transform visual;
        [SerializeField] private Animator animator;
        [SerializeField] private Poses currentPoses, purifiedPoses;
        [SerializeField] private Vector3[] patrol;
        [SerializeField] private float hoverHeight;
        [SerializeField] private LayerMask worldMask = 1;
        [SerializeField] private float perceptionRadius = 8f;
        [SerializeField] private float thinkInterval = .23f;
        [SerializeField] private float thinkOffset;
        [SerializeField] private CombatTarget encounter;
        [SerializeField] private RealmNpc localThreat;
        [SerializeField] private bool offersDialogueAfterPurification;
        [SerializeField] private bool bindAgentAfterLoad;
        [SerializeField] private bool riftFighter;
        [SerializeField] private bool exteriorResident;
        [SerializeField] private RealmNpc conversationPartner;
        private const float SimulationRadius = 95f;
        private const float RenderRadius = 70f;
        private const float ShadowRadius = 18f;
        private Renderer[] renderers;
        private ShadowCastingMode[] authoredShadows;
        private Animator[] visualAnimators;
        private float nextRenderCheck;
        private bool rendered = true, castsShadows = true, hasGraphics;
        private AnimatorCullingMode? cullingMode;

        public bool RiftActive { get; private set; }
        internal bool KeepsWorldState => Boss || riftFighter ||
            State == NpcState.Purified || State == NpcState.Ally;
        internal void SetRiftFighter(bool active, int health)
        {
            ShowRiftFighter(active);
            if (!active) return;
            if (agent.isOnNavMesh) agent.Warp(home);
            encounter.ResetRiftHealth(health);
            SetState(NpcState.Corrupted);
            target = null;
        }
        private void ShowRiftFighter(bool active)
        {
            RiftActive = active;
            visual.gameObject.SetActive(active);
            hurtbox.enabled = active;
            if (!active && agent.enabled) Halt();
        }
        [SerializeField] private string[] ambientClips;
        [SerializeField] private string[] normalAmbientClips;
        [SerializeField] private string greetClip, celebrateClip, allyAttackClip;
        private int ambientIndex;
        private bool viewerNear;
        private float nextAmbient, flavorUntil, allyReady;
        private RealmNpc supportTarget;
        private PlayerCombat escortLeader;
        private Vector3 escortDestination;
        private FractureRift ritual;
        internal FractureRift RitualTarget { get; set; }
        internal bool BeginRitual(FractureRift arena)
        {
            if (!agent.isOnNavMesh || escortLeader || ritual) return false;
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            Vector3 center = arena.transform.position;
            for (int i = 0; i < 8; i++)
            {
                var offset = Quaternion.Euler(0, i * 45f, 0) * Vector3.forward * 2f;
                if (!NavMesh.SamplePosition(center + offset, out var floor, .65f, filter) ||
                    (floor.position - center).sqrMagnitude < 1.35f * 1.35f ||
                    Physics.CheckCapsule(floor.position + Vector3.up * .45f, floor.position + Vector3.up * 1.3f,
                        .28f, worldMask, QueryTriggerInteraction.Ignore))
                    continue;
                Halt();
                if (!agent.Warp(floor.position)) continue;
                ritual = arena;
                SetState(NpcState.Interact);
                return true;
            }
            return false;
        }

        internal void EndRitual()
        {
            ritual = null;
            if (agent.isOnNavMesh) agent.Warp(home);
            SetState(NpcState.Idle);
        }

        private bool BeginEscort(PlayerCombat player)
        {
            if (!agent.isOnNavMesh) return false;
            for (int i = 0; i < 12; ++i)
            {
                Vector3 direction = Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward;
                if (!NavMesh.SamplePosition(home + direction * 12f, out var floor, 2f, agent.areaMask) ||
                    (floor.position - home).sqrMagnitude < 64f ||
                    !agent.CalculatePath(floor.position, route) || route.status != NavMeshPathStatus.PathComplete) continue;
                escortDestination = floor.position;
                escortLeader = player;
                SetState(NpcState.Patrol);
                return true;
            }
            return false;
        }

        private void UpdateEscort()
        {
            if (!Living(escortLeader))
            {
                escortLeader = null;
                if (agent.isOnNavMesh) agent.Warp(home);
                SetState(NpcState.Idle);
                return;
            }
            float squareDistance = (escortLeader.transform.position - transform.position).sqrMagnitude;
            if (squareDistance > 49f) { Halt(); return; }
            if ((escortDestination - transform.position).sqrMagnitude > .8f * .8f)
            {
                Go(escortDestination, 2.2f, .5f);
                return;
            }
            if (!QuestCampaign.Current.Record(QuestEvent.Escort, npcId)) return;
            escortLeader = null;
            SetState(NpcState.Idle);
            PlayFlavor(celebrateClip, 1.4f);
        }
        private float supportImpact;
        private readonly Collider[] supportHits = new Collider[32];
        private RealmBoss Boss => encounter ? encounter.Boss : null;

        [SerializeField] private string npcId;
        [SerializeField, TextArea] private string[] dialogueLines;
        private QuestDialogue dialogue;
        private int line;
        public string NpcId => npcId;
        internal string HudName => displayName;
        internal CombatTarget HudEncounter => encounter;
        internal bool VisibleBoss => Boss && !FinalBattle.BlocksBoss(npcId) &&
            (State == NpcState.Alert || State == NpcState.Combat || State == NpcState.Weakened);
        public int DialogueLine => line;
        internal DialogueFrame DialogueFor(PlayerCombat actor)
        {
            if (actor != conversation || !dialogueVisible) return null;
            return new DialogueFrame
            {
                speaker = displayName,
                line = State == NpcState.Interact ? "Conversación completada" : dialogue?.Lines[line] ?? speech,
                prompt = State == NpcState.Talk ? InteractionLabel : ""
            };
        }
        private bool dialogueVisible => State == NpcState.Talk || State == NpcState.Interact;
        private bool replicatedWindup;
        private uint replicaFrames;
        private MotionFrame replicaMotion;
        private int replicaPose;

        internal NpcFrame CaptureFrame()
        {
            var frame = new NpcFrame
            {
                id = npcId,
                health = encounter ? encounter.Health.Current : 0,
                state = (int)State,
                windup = encounter && encounter.WindingUp,
                maximum = encounter ? encounter.Health.Maximum : 0,
                phase = Boss ? Boss.Phase : (byte)0,
                secondForm = Boss && Boss.InSecondForm,
                riftActive = RiftActive,
                warning = Boss && Boss.TelegraphActive ? Boss.WarningCenter : Vector3.zero,
                motion = new MotionFrame { position = transform.position, yaw = transform.eulerAngles.y, pitch = hover }
            };
            if ((!riftFighter || RiftActive) && !dormant)
                RealmAnimation.Capture(animator, ref frame.motion);
            return frame;
        }

        internal void ApplyFrame(NpcFrame frame)
        {
            if (RealmSession.HasAuthority) return;
            State = (NpcState)frame.state;
            if (riftFighter && RiftActive != frame.riftActive) ShowRiftFighter(frame.riftActive);
            if (riftFighter && !RiftActive) return;
            replicatedWindup = frame.windup;
            replicaMotion = frame.motion;
            if (replicaFrames++ == 0) transform.SetPositionAndRotation(frame.motion.position, Quaternion.Euler(0,frame.motion.yaw,0));
            if (encounter)
            {
                bool purified = State == NpcState.Purified || State == NpcState.Ally ||
                    (offersDialogueAfterPurification && IsDialogueState(State));
                if (Boss && !purified) Boss.ApplyPhase(frame.phase, frame.secondForm);
                encounter.ApplyReplica(frame, purified);
                if (purified && !usesPurifiedPoses)
                {
                    animator = encounter.PurifiedAnimator;
                    usesPurifiedPoses = true;
                    replicaPose = 0;
                }
            }
            if (encounter && !usesPurifiedPoses && animator != encounter.CurrentAnimator)
            {
                animator = encounter.CurrentAnimator;
                replicaPose = 0;
            }
        }

        private static readonly ProfilerMarker Decisions = new ProfilerMarker("HoraAventura.NPC.Decisions");
        private NavMeshPath route;
        private NavMeshAgent agent;
        private CapsuleCollider hurtbox;
        private Vector3 home, lastGoal, baseCenter;
        private PlayerCombat target, conversation, leader;
        private int waypoint, pose;
        private float nextThink, holdUntil, nextRoute, hover, groundLimit;
        private bool hasGoal, dormant, usesPurifiedPoses;

        public NpcState State { get; private set; }
        public PlayerCombat Target => target;
        public float Hover => hover;

        private static bool IsDialogueState(NpcState state) => state == NpcState.Idle || state == NpcState.Patrol ||
            state == NpcState.Talk || state == NpcState.Interact;

        public override bool CanInteract => !riftFighter && !ritual && !escortLeader && CanInteractNpc;
        private bool CanInteractNpc => npcId != FinalBattle.BossId || State == NpcState.Weakened
            ? CanInteractNormally : false;

        private bool CanInteractNormally => State == NpcState.Weakened || State == NpcState.Purified ||
            ((!encounter || offersDialogueAfterPurification) && IsDialogueState(State));
        public override string InteractionLabel => State switch
        {
            NpcState.Weakened => "Purificar " + displayName,
            NpcState.Purified when !offersDialogueAfterPurification => "Reclutar " + displayName,
            NpcState.Talk => dialogue != null && line == dialogue.Lines.Length - 1 ?
                (dialogue.Action == DialogueAction.Accept ? "Aceptar misión" : dialogue.Action == DialogueAction.Claim ? "Recibir recompensa" : "Confirmar") : "Continuar",
            _ => (QuestCampaign.Current.IsObjectiveActive(QuestEvent.Escort, npcId) ? "Escoltar a " : "Hablar con ") + displayName
        };

        private void Start()
        {
            nextAmbient = Time.time + UnityEngine.Random.Range(6f, 14f);
            route = new NavMeshPath();
            agent = GetComponent<NavMeshAgent>();
            hurtbox = GetComponent<CapsuleCollider>();
            baseCenter = hurtbox.center;
            hasGraphics = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            renderers = visual.GetComponentsInChildren<Renderer>(true);
            authoredShadows = new ShadowCastingMode[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) authoredShadows[i] = renderers[i].shadowCastingMode;
            visualAnimators = visual.GetComponentsInChildren<Animator>(true);
            RefreshRendering();
            nextRenderCheck = Time.unscaledTime + Mathf.Repeat(thinkOffset, .16f);
            if (riftFighter) ShowRiftFighter(false);
            home = transform.position;
            if (!RealmSession.HasAuthority)
            {
                agent.enabled = false;
                return;
            }
            if (bindAgentAfterLoad)
            {
                var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
                if (NavMesh.SamplePosition(home, out var surface, 1.25f, filter))
                {
                    transform.position = home = surface.position;
                    agent.enabled = true;
                }
            }
            SetState(encounter ? NpcState.Corrupted : NpcState.Idle);
            if (encounter && !string.IsNullOrEmpty(npcId) && QuestCampaign.Current.WasPurified(npcId))
            {
                PresentPurified(false);
                if (QuestCampaign.Current.WasRecruited(npcId)) SetState(NpcState.Ally);
            }
            holdUntil = Time.time + .85f;
            nextThink = Time.time + thinkOffset;
        }

        private void RefreshRendering()
        {
            var viewer = RealmSession.LocalActor;
            var players = PlayerCombat.ActivePlayers;
            if (!viewer && !RealmSession.InRoom && players.Count > 0) viewer = players[0];
            float distance = hasGraphics && viewer ? (viewer.transform.position - transform.position).sqrMagnitude : float.PositiveInfinity;
            bool visible = distance <= RenderRadius * RenderRadius;
            if (rendered != visible)
            {
                rendered = visible;
                foreach (var model in renderers) model.forceRenderingOff = !visible;
                replicaPose = 0;
            }
            bool shadows = distance <= ShadowRadius * ShadowRadius;
            if (castsShadows == shadows) return;
            castsShadows = shadows;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].shadowCastingMode = shadows ? authoredShadows[i] : ShadowCastingMode.Off;
        }

        private void Update()
        {
            if (riftFighter && !RiftActive) return;
            if (Time.unscaledTime >= nextRenderCheck)
            {
                nextRenderCheck = Time.unscaledTime + .16f;
                RefreshRendering();
            }
            bool authoritative = RealmSession.HasAuthority;
            bool nearPlayer = authoritative && FindNearest(SimulationRadius, false);
            var culling = nearPlayer && !hasGraphics ? AnimatorCullingMode.AlwaysAnimate :
                nearPlayer || rendered ? AnimatorCullingMode.CullUpdateTransforms : AnimatorCullingMode.CullCompletely;
            if (cullingMode != culling)
            {
                cullingMode = culling;
                foreach (var rig in visualAnimators) rig.cullingMode = culling;
            }
            if (!authoritative)
            {
                if (!rendered || replicaFrames == 0) return;
                RealmAnimation.Apply(animator, replicaMotion, ref replicaPose);
                float blend = 1f - Mathf.Exp(-18f * Time.deltaTime);
                transform.position = Vector3.Lerp(transform.position, replicaMotion.position, blend);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, replicaMotion.yaw, 0), blend);
                hover = Mathf.Lerp(hover, replicaMotion.pitch, blend);
                visual.localPosition = Vector3.up * hover;
                hurtbox.center = baseCenter + Vector3.up * hover;
                return;
            }
            if (!nearPlayer && !ritual && !escortLeader && !RitualTarget && State != NpcState.Ally)
            {
                if (Time.time >= nextThink)
                {
                    if (!dormant) PauseSimulation();
                    nextThink = Time.time + .45f;
                }
                return;
            }
            if (dormant || Time.time >= nextThink)
            {
                dormant = false;
                using (Decisions.Auto()) Decide();
                nextThink = Time.time + thinkInterval;
            }

            if (State == NpcState.Combat && target) encounter.TickAttack(target);
            if (RitualTarget && !target && encounter.State == CorruptionState.Corrupted)
                encounter.TickRitualAttack(RitualTarget);
            if (supportTarget && Time.time >= supportImpact)
            {
                if (State == NpcState.Ally && Living(leader) && CanSupport(supportTarget) &&
                    Vector3.SqrMagnitude(supportTarget.transform.position - transform.position) < 3.2f * 3.2f)
                    supportTarget.encounter.TakeStrike(leader.GetComponent<RealmPlayer>().Progress.Has(OooRelic.RoyalSeal) ? 17 : 10, new Color(.47f, 1f, .82f));
                supportTarget = null;
            }
            UpdateHover();
            if (encounter && !usesPurifiedPoses && animator != encounter.CurrentAnimator)
            {
                animator = encounter.CurrentAnimator;
                pose = 0;
            }
            Animate();
        }

        private void PauseSimulation()
        {
            dormant = true;
            target = conversation = null;
            viewerNear = false;
            if (encounter) encounter.CancelAttack();
            if (State != NpcState.Purified && State != NpcState.Weakened)
                SetState(encounter ? NpcState.Corrupted : NpcState.Idle);
            Halt();
            if (agent.isOnNavMesh) Animate();
        }

        private void Decide()
        {
            if (ritual) return;
            if (escortLeader) { dormant = false; UpdateEscort(); return; }
            if (encounter && encounter.State == CorruptionState.Corrupted && FinalBattle.BlocksBoss(npcId))
            {
                target = null;
                Halt();
                return;
            }

            var viewer = FindNearest(exteriorResident ? SimulationRadius : 32f, false);
            bool close = viewer && Vector3.SqrMagnitude(viewer.transform.position - transform.position) < 25f;
            if (close && !viewerNear && (State == NpcState.Idle || State == NpcState.Patrol || State == NpcState.Purified))
                PlayFlavor(greetClip, 1.2f);
            viewerNear = close;
            if (!viewer && !RitualTarget && State != NpcState.Ally && State != NpcState.Purified && State != NpcState.Weakened)
            {
                target = conversation = null;
                if (encounter) encounter.CancelAttack();
                SetState(encounter && encounter.State == CorruptionState.Corrupted ? NpcState.Corrupted : NpcState.Idle, .35f);
                Halt();
                return;
            }

            if (encounter)
            {
                if (encounter.State == CorruptionState.Corrupted)
                {
                    ThinkHostile();
                    return;
                }
                if (encounter.State == CorruptionState.Weakened)
                {
                    SetState(NpcState.Weakened);
                    target = null;
                    Halt();
                    return;
                }
            }

            if (State == NpcState.Purified && !offersDialogueAfterPurification)
            {
                if (viewer && Time.time >= nextAmbient && normalAmbientClips != null && normalAmbientClips.Length > 0)
                {
                    nextAmbient = Time.time + UnityEngine.Random.Range(6f,14f);
                    PlayFlavor(normalAmbientClips[ambientIndex++ % normalAmbientClips.Length], 2f);
                }
                return;
            }
            if (State == NpcState.Ally)
            {
                if (!Living(leader)) leader = FindNearest(32f, false);
                if (Living(leader) && SupportLeader()) return;
                if (leader && (leader.transform.position - transform.position).sqrMagnitude > 3.1f * 3.1f)
                    Go(leader.transform.position, 3.65f, 2.6f);
                else Halt();
                return;
            }

            Vector3 danger = localThreat ? localThreat.transform.position - transform.position : Vector3.zero;
            if (localThreat && (localThreat.State == NpcState.Combat || localThreat.State == NpcState.Alert)
                && danger.sqrMagnitude < 7.5f * 7.5f)
            {
                conversation = null;
                SetState(NpcState.Flee, 1.25f);
                holdUntil = Time.time + 1.25f;
                Flee(danger);
                return;
            }
            if (State == NpcState.Flee && Time.time < holdUntil) return;
            if (State == NpcState.Talk || State == NpcState.Interact)
            {
                if (Living(conversation) && WithinInteraction(conversation.gameObject) && Time.time < holdUntil)
                {
                    Face(conversation.transform.position);
                    return;
                }
                conversation = null;
            }
            if (Time.time < flavorUntil) { Halt(); return; }
            if (viewer && State == NpcState.Idle && Time.time >= nextAmbient)
            {
                var bank = usesPurifiedPoses ? normalAmbientClips : ambientClips;
                nextAmbient = Time.time + UnityEngine.Random.Range(6f, 14f);
                if (bank != null && bank.Length > 0 && PlayFlavor(bank[ambientIndex++ % bank.Length], 2f))
                {
                    Halt();
                    return;
                }
            }
            Patrol(false);
        }

        private bool CanSupport(RealmNpc enemy) =>
            enemy && enemy.encounter && enemy.encounter.State == CorruptionState.Corrupted &&
            Vector3.SqrMagnitude(enemy.transform.position - leader.transform.position) <= 81f &&
            !Physics.Linecast(transform.position + Vector3.up, enemy.encounter.AimPoint, worldMask, QueryTriggerInteraction.Ignore);

        private bool SupportLeader()
        {
            if (supportTarget) { Halt(); return true; }
            RealmNpc best = null;
            float distance = 81f;
            int count = Physics.OverlapSphereNonAlloc(leader.transform.position, 9f, supportHits, 1 << 6,
                QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                var npc = supportHits[i].GetComponentInParent<RealmNpc>();
                if (!CanSupport(npc)) continue;
                float sqr = Vector3.SqrMagnitude(npc.transform.position - transform.position);
                if (sqr >= distance) continue;
                distance = sqr;
                best = npc;
            }
            if (!best) return false;
            if (distance > 7.3f) { Go(best.transform.position, 3.4f, 2.3f); return true; }
            Halt();
            Face(best.transform.position);
            if (Time.time >= allyReady)
            {
                allyReady = Time.time + 2.8f;
                supportImpact = Time.time + .42f;
                supportTarget = best;
                PlayFlavor(allyAttackClip, .95f);
            }
            return true;
        }

        private void ThinkHostile()
        {
            var found = FindNearest(perceptionRadius, true);
            if (found != target)
            {
                target = found;
                if (!Boss) encounter.CancelAttack();
            }

            if (!target || (target.transform.position - home).sqrMagnitude > 17f * 17f)
            {
                target = null;
                if (!RitualTarget) encounter.CancelAttack();
                bool resting = (home - transform.position).sqrMagnitude < .75f * .75f;
                if (resting && !dormant && Time.time >= nextAmbient && ambientClips != null && ambientClips.Length > 0)
                {
                    nextAmbient = Time.time + UnityEngine.Random.Range(6f, 14f);
                    PlayFlavor(ambientClips[ambientIndex++ % ambientClips.Length], 1.65f);
                }
                if (RitualTarget)
                {
                    SetState(NpcState.Combat);
                    Go(RitualTarget.DefenderPosition, 3f, 1.2f);
                }
                else Patrol(true);
                return;
            }
            if (State != NpcState.Alert && State != NpcState.Combat)
            {
                SetState(NpcState.Alert, .52f);
                Halt();
            }
            if (State == NpcState.Alert)
            {
                Face(target.transform.position);
                if (Time.time < holdUntil) return;
                if (Boss) Boss.Begin();
                SetState(NpcState.Combat);
            }

            if (encounter.InRange(target) || encounter.HoldsPose || encounter.WindingUp)
            {
                Halt();
                if (!encounter.WindingUp) Face(target.transform.position);
            }
            else Go(target.transform.position, 3.35f * encounter.SpeedMultiplier, 1.70f);
        }

        private void Patrol(bool corrupted)
        {
            if (corrupted)
            {
                SetState(NpcState.Corrupted);
                if (exteriorResident && patrol.Length != 0)
                {
                    if ((patrol[waypoint] - transform.position).sqrMagnitude < .45f * .45f)
                        waypoint = (waypoint + 1) % patrol.Length;
                    Go(patrol[waypoint], 1.75f, .18f);
                    return;
                }
                if ((home - transform.position).sqrMagnitude > .75f * .75f)
                {
                    Go(home, 1.75f, .25f);
                    return;
                }
                Halt();
                return;
            }

            if (State != NpcState.Idle && State != NpcState.Patrol) SetState(NpcState.Idle, .75f);
            if (State == NpcState.Idle)
            {
                Halt();
                if (conversationPartner) Face(conversationPartner.transform.position);
                if (patrol.Length == 0 || Time.time < holdUntil) return;
                SetState(NpcState.Patrol);
            }
            if ((patrol[waypoint] - transform.position).sqrMagnitude <= .45f * .45f)
            {
                waypoint = (waypoint + 1) % patrol.Length;
                SetState(NpcState.Idle, .8f);
                Halt();
                return;
            }
            Go(patrol[waypoint], 1.55f, .18f);
        }

        private void Flee(Vector3 danger)
        {
            if (Time.time < nextRoute || !agent.isOnNavMesh) return;
            var away = Vector3.ProjectOnPlane(-danger, Vector3.up).normalized;
            if (away.sqrMagnitude < .01f) away = -transform.forward;
            for (int i = 0; i < 3; i++)
            {
                var turn = Quaternion.AngleAxis(i == 0 ? 0f : i == 1 ? -65f : 65f, Vector3.up);
                var point = transform.position + turn * away * 5f;
                if (!NavMesh.SamplePosition(point, out var hit, 1.1f, agent.areaMask) ||
                    !agent.CalculatePath(hit.position, route) || route.status != NavMeshPathStatus.PathComplete)
                    continue;
                agent.speed = 3.2f;
                agent.stoppingDistance = .24f;
                agent.isStopped = false;
                agent.SetPath(route);
                hasGoal = true;
                nextRoute = Time.time + .62f;
                return;
            }
            Halt();
            nextRoute = Time.time + .62f;
        }

        private void Go(Vector3 point, float speed, float arrival)
        {
            if (!agent.isOnNavMesh) return;
            agent.speed = speed;
            agent.stoppingDistance = arrival;
            if (hasGoal && ((point - lastGoal).sqrMagnitude < .6f * .6f || Time.time < nextRoute)) return;

            nextRoute = Time.time + .48f;
            if (!NavMesh.SamplePosition(point, out var hit, 1.3f, agent.areaMask) ||
                !agent.CalculatePath(hit.position, route) || route.status != NavMeshPathStatus.PathComplete)
            {
                Halt();
                return;
            }

            agent.isStopped = false;
            hasGoal = agent.SetPath(route);
            lastGoal = point;
        }

        private void Halt()
        {
            if (!hasGoal) return;
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            hasGoal = false;
            nextRoute = 0f;
        }

        private PlayerCombat FindNearest(float radius, bool testSight)
        {
            PlayerCombat result = null;
            float best = radius * radius;
            var players = PlayerCombat.ActivePlayers;
            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];
                if (!Living(player)) continue;
                float distance = (player.transform.position - transform.position).sqrMagnitude;
                if (distance >= best || (testSight && !CanSee(player.transform.position))) continue;
                best = distance;
                result = player;
            }
            return result;
        }

        private static bool Living(PlayerCombat player) => player && player.isActiveAndEnabled && player.Health && !player.Health.Depleted;
        private bool CanSee(Vector3 point) => !Physics.Linecast(transform.position + Vector3.up * (1.05f + hover),
            point + Vector3.up * 1.05f, worldMask, QueryTriggerInteraction.Ignore);
        private bool WithinInteraction(GameObject player) =>
            (player.transform.position - transform.position).sqrMagnitude < 3.45f * 3.45f && CanSee(player.transform.position);

        public override void Interact(GameObject actor)
        {
            if (!RealmSession.HasAuthority || !CanInteract || !WithinInteraction(actor) || !actor.TryGetComponent<PlayerCombat>(out var player) || !Living(player)) return;
            if (State != NpcState.Talk && QuestCampaign.Current.IsObjectiveActive(QuestEvent.Escort, npcId))
            {
                BeginEscort(player);
                return;
            }
            Halt();
            Face(player.transform.position);
            switch (State)
            {
                case NpcState.Weakened:
                    bool purified = npcId == FinalBattle.BossId
                        ? FinalBattle.Current && FinalBattle.Current.Purify()
                        : QuestCampaign.Current.Record(QuestEvent.Purify, npcId);
                    if (purified) PresentPurified(true);
                    break;
                case NpcState.Purified when !offersDialogueAfterPurification:
                    if (!QuestCampaign.Current.Record(QuestEvent.Recruit, npcId)) break;
                    leader = player;
                    SetState(NpcState.Ally);
                    break;
                case NpcState.Talk:
                    if (conversation != player || dialogue == null) break;
                    if (line + 1 < dialogue.Lines.Length) ++line;
                    else if (QuestCampaign.Current.FinishDialogue(npcId, dialogue))
                    {
                        SetState(NpcState.Interact, 1.4f);
                        if (dialogue.Action == DialogueAction.Claim)
                        {
                            var performer = string.IsNullOrEmpty(dialogue.CompletionNpc) ? this :
                                QuestCampaign.Current.FindQuestNpc(dialogue.CompletionNpc);
                            if (performer)
                            {
                                string clip = string.IsNullOrEmpty(dialogue.CompletionAnimation) ?
                                    performer.celebrateClip : dialogue.CompletionAnimation;
                                performer.PlayFlavor(clip, performer == this ? 2.6f : 8f);
                            }
                        }
                    }
                    holdUntil = Time.time + (State == NpcState.Talk ? 24f : 1.4f);
                    break;
                default:
                    conversation = player;
                    dialogue = QuestCampaign.Current.DialogueFor(npcId, dialogueLines?.Length > 0 ? dialogueLines : new[] { speech });
                    line = 0;
                    SetState(NpcState.Talk, 24f);
                    break;
            }
        }

        private void PresentPurified(bool showEffects)
        {
            encounter.Purify(showEffects);
            animator = encounter.PurifiedAnimator;
            usesPurifiedPoses = true;
            pose = 0;
            SetState(NpcState.Purified);
            if (showEffects) PlayFlavor(celebrateClip, 1.5f);
        }

        private void SetState(NpcState next, float hold = 0f)
        {
            if (State == next) return;
            State = next;
            holdUntil = Time.time + hold;
            hasGoal = hasGoal && next == NpcState.Patrol;
            if (!hasGoal && agent.isOnNavMesh && agent.hasPath)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            nextRoute = 0f;
        }

        private void Face(Vector3 position)
        {
            var direction = Vector3.ProjectOnPlane(position - transform.position, Vector3.up);
            if (direction.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(direction);
        }

        private void UpdateHover()
        {
            if (hoverHeight <= 0f) return;
            float targetHeight = dormant ? 0f : Mathf.Min(groundLimit, hoverHeight + .12f * Mathf.Sin(Time.time * 3.2f + home.x));
            hover = Mathf.MoveTowards(hover, targetHeight, 2.8f * Time.deltaTime);
            visual.localPosition = Vector3.up * hover;
            hurtbox.center = baseCenter + Vector3.up * hover;
        }

        private void LateUpdate()
        {
            if (!RealmSession.HasAuthority || hoverHeight <= 0f || dormant || Time.time < nextClearance) return;
            nextClearance = Time.time + .19f;
            groundLimit = hoverHeight + .12f;
            var origin = transform.position + Vector3.up * 1.35f;
            if (Physics.SphereCast(origin, .32f, Vector3.up, out var hit, groundLimit, worldMask, QueryTriggerInteraction.Ignore))
                groundLimit = Mathf.Max(0f, hit.distance - .10f);
        }
        private float nextClearance;

        private bool PlayFlavor(string clip, float duration)
        {
            if (string.IsNullOrEmpty(clip) || !animator) return false;
            int hash = Animator.StringToHash(clip);
            if (!animator.HasState(0, hash)) return false;
            flavorUntil = Time.time + duration;
            pose = 0;
            animator.CrossFadeInFixedTime(hash, .1f);
            return true;
        }

        private void Animate()
        {
            if (encounter && (encounter.HoldsPose || (Boss && Boss.TelegraphActive)))
            {
                pose = 0;
                return;
            }

            if (Time.time < flavorUntil && State != NpcState.Alert && State != NpcState.Combat &&
                State != NpcState.Talk && State != NpcState.Flee && State != NpcState.Weakened) return;
            var set = usesPurifiedPoses ? purifiedPoses : currentPoses;
            bool moving = agent.velocity.sqrMagnitude > .0225f;
            string name = State switch
            {
                NpcState.Talk => set.talk,
                NpcState.Interact => set.interact,
                NpcState.Alert => set.alert,
                NpcState.Flee when moving => set.flee,
                NpcState.Weakened => set.weakened,
                _ => moving ? set.move : set.idle
            };

            int hash = Animator.StringToHash(name);
            if (hash == pose || !animator.HasState(0, hash)) return;
            pose = hash;
            animator.CrossFadeInFixedTime(hash, .10f);
        }

    }
}
