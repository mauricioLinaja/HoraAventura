using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HoraAventura
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
    public sealed class GameplayHUDController : MonoBehaviour
    {
        [SerializeField] private HUDTheme theme;
        private static GameplayHUDController current;
        internal static bool MenuOpen => current && (current.prompt.MenuOpen || current.map.Open);
        internal static bool PointerOverHUD => current && EventSystem.current && EventSystem.current.IsPointerOverGameObject();
        private PlayerStatusHUD status;
        private RectTransform waypoint, quickHelp;
        private TMPro.TextMeshProUGUI waypointLabel;
        private float helpUntil;
        private int lastWaypointDistance = -1;
        private string lastWaypointAction;
        private string lastWaypointSymbol;
        private Camera waypointCamera;
        private Image[] npcQuestIcons;
        private readonly Dictionary<RealmNpc, int> npcQuestStates = new();
        private TMPro.TextMeshProUGUI sealBanner;
        private int previousSeals = -1;
        private float sealBannerUntil;
        private string travelGoal;
        private LineRenderer goalBeam, goalRing;
        private Material goalMaterial;
        private static readonly string[] RealmCodes = { "dulce", "helado", "fuego", "noche" };
        private static readonly string[] RealmNames = { "Reino Dulce", "Reino Helado", "Reino de Fuego", "Nocheosfera" };
        private UnityEngine.AI.NavMeshPath guidePath;
        private readonly Vector3[] guideCorners = new Vector3[96];
        private readonly LineRenderer[] guideArrows = new LineRenderer[10];
        private Material guideMaterial;
        private float nextGuideRefresh;
        private bool showGuide = true;
        private CompassHUD compass;
        private MinimapController map;
        private MissionTrackerHUD mission;
        private PartyHealthHUD party;
        private AbilityBarHUD abilities;
        private ComboHUD combo;
        private ControlsHintHUD hints;
        private InteractionPromptHUD prompt;
        private readonly HudBindings bindings = new();
        private readonly List<MinimapMarker> fixedMarkers = new(30), markers = new(40);
        private RealmPlayer local;
        private RealmNpc[] npcs;
        private RealmFrontierGate[] gates;
        private WorldActivity[] activities;
        private FractureRift[] rifts;
        private RealmPortal[] portals;
        private QuestProgress selected;
        private QuestCampaign source;
        private string trackedQuest, previousQuestRegion;
        private bool questDirty;
        private Vector3? activePosition;
        private readonly Unity.Profiling.ProfilerMarker updateMarker = new("HoraAventura.HUD.Update");
        private RealmNpc trackedBoss;
        private DialogueFrame dialogue;
        private Canvas hudCanvas;
        private float nextRefresh;
        private MinimapRealmConfig currentMap, worldMap;

        private void Awake()
        {
            guidePath = new UnityEngine.AI.NavMeshPath();
            hudCanvas = GetComponent<Canvas>();
            var ui = new HudUI(theme);
            var layer = ui.Place(transform, "Modals", HudUI.C, 0, 0, 0, 0);
            HudUI.Fit(layer);
            status = new PlayerStatusHUD(ui, transform);
            compass = new CompassHUD(ui, transform);
            map = new MinimapController(ui, transform, layer);
            mission = new MissionTrackerHUD(ui, transform);
            party = new PartyHealthHUD(ui, transform);
            abilities = new AbilityBarHUD(ui, transform);
            combo = new ComboHUD(ui, transform);
            hints = new ControlsHintHUD(ui, transform);
            prompt = new InteractionPromptHUD(ui, transform, layer, ToggleMenu, hints.Toggle);
            waypoint = ui.Panel(transform, "WorldWaypointHUD", HudUI.C, 0, 0, 420, 50, theme.ribbon);
            waypointLabel = ui.Text(waypoint, "Objetivo", HudUI.C, 0, 0, 385, 41, 19, bold: true,
                align: TMPro.TextAlignmentOptions.Center);
            waypointLabel.enableAutoSizing = true;
            waypointLabel.fontSizeMin = 13;
            waypointLabel.fontSizeMax = 19;
            waypointLabel.raycastTarget = false;
            var waypointGroup = waypoint.gameObject.AddComponent<CanvasGroup>();
            waypointGroup.blocksRaycasts = false;
            quickHelp = ui.Panel(transform, "Guía rápida", HudUI.C, 0, -275, 670, 110, theme.ribbon);
            ui.Text(quickHelp, "Ayuda", HudUI.C, 0, 0, 620, 95, 18,
                "Sigue el marcador y pulsa E para interactuar.\nM abre el mapa de Ooo.\nReúne los cuatro sellos para entrar al Santuario.",
                align: TMPro.TextAlignmentOptions.Center);
            quickHelp.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            helpUntil = Time.unscaledTime + 9f;
            npcQuestIcons = new Image[24];
            for (int i = 0; i < npcQuestIcons.Length; ++i)
            {
                var pin = ui.Place(transform, "Indicador de misión NPC", HudUI.C, 0, 0, 36, 36);
                ui.Art(pin, theme.disc, Color.white);
                npcQuestIcons[i] = ui.Art(pin, "Símbolo", HudUI.C, 0, 0, 27, 27, theme.markers[2], theme.gold);
                pin.gameObject.SetActive(false);
            }
            var banner = ui.Panel(transform, "Aviso de sello", HudUI.TC, 0, -138, 720, 76, theme.ribbon);
            sealBanner = ui.Text(banner, "Sello obtenido", HudUI.C, 0, 0, 670, 62, 28,
                tint: theme.gold, bold: true, align: TMPro.TextAlignmentOptions.Center);
            banner.gameObject.SetActive(false);
            layer.SetAsLastSibling();
            worldMap = theme.maps[theme.maps.Length - 1];
            current = this;
        }

        private void Start()
        {
            npcs = FindObjectsByType<RealmNpc>();
            gates = FindObjectsByType<RealmFrontierGate>();
            activities = FindObjectsByType<WorldActivity>();
            portals = FindObjectsByType<RealmPortal>();
            rifts = FindObjectsByType<FractureRift>();
            if (EventSystem.current) return;
            var events = new GameObject("GameplayEventSystem");
            events.transform.SetParent(transform, false);
            events.AddComponent<EventSystem>();
            events.AddComponent<InputSystemUIInputModule>();
        }

        private void OnDestroy()
        {
            if (source != null) source.Changed -= MarkQuestDirty;
            if (goalMaterial) Destroy(goalMaterial);
            if (guideMaterial) Destroy(guideMaterial);
            if (current == this) current = null;
        }

        private void MarkQuestDirty() { questDirty = true; nextRefresh = 0f; }

        private void ToggleMenu()
        {
            if (map.Open) { map.Hide(); return; }
            if (prompt.MenuOpen) prompt.CloseMenu();
            else prompt.OpenMenu();
        }

        private void Update()
        {
            if (!local)
                foreach (var combat in PlayerCombat.ActivePlayers)
                    if (combat && combat.TryGetComponent<RealmPlayer>(out var player) && player.IsLocal)
                    {
                        local = player;
                        break;
                    }
            hudCanvas.enabled = local;
            if (!local || !local.HudControls) return;
            using var measurement = updateMarker.Auto();
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.vKey.wasPressedThisFrame) { showGuide = !showGuide; nextGuideRefresh = 0; }
                if (keyboard.hKey.wasPressedThisFrame) helpUntil = Time.unscaledTime + 7f;
                if (keyboard.f1Key.wasPressedThisFrame) hints.Toggle();
                if (keyboard.escapeKey.wasPressedThisFrame) ToggleMenu();
                if (keyboard.mKey.wasPressedThisFrame && !prompt.MenuOpen) map.Toggle();
            }
            if (bindings.Refresh(local.HudControls))
            {
                hints.Bind(bindings);
                abilities.Bind(bindings);
                prompt.Bind(bindings);
            }

            var region = local.CurrentRealmLabel;
            if (region != previousQuestRegion)
            {
                previousQuestRegion = region;
                QuestCampaign.Current.StartRegionalCampaign(region);
            }
            var config = worldMap;
            foreach (var candidate in theme.maps)
                if (candidate.realm == region || (candidate.emblem == 4 && FinalBattle.Current))
                {
                    config = candidate;
                    break;
                }
            var origin = local.transform.position;
            if (Time.unscaledTime >= nextRefresh || config != currentMap)
            {
                nextRefresh = Time.unscaledTime + .15f;
                currentMap = config;
                map.RefreshQuestList(QuestCampaign.Current);
                CollectWorld(origin);
                mission.Refresh(selected, currentMap);
            }

            markers.Clear();
            if (activePosition is Vector3 goal) markers.Add(new MinimapMarker(goal, 0));
            if (RealmSession.InRoom)
                for (int slot = 0; slot < 5; ++slot)
                    if (RealmSession.TryGetActor(slot, out var teammate) && teammate != local)
                        markers.Add(new MinimapMarker(teammate.transform.position, 1, slot));
            markers.AddRange(fixedMarkers);
            status.Refresh(local, activePosition, currentMap);
            bool mapOpen = map.Open;
            bool showWorld = !mapOpen && !prompt.MenuOpen;
            if (!waypointCamera) waypointCamera = Camera.main;
            RefreshSealBanner(showWorld);
            RefreshNpcIcons(showWorld, origin);
            RefreshGoalEffect(showWorld);
            RefreshWaypoint(showWorld, origin);
            RefreshQuestPath(showWorld, origin);
            quickHelp.gameObject.SetActive(showWorld && Time.unscaledTime < helpUntil);
            compass.Show(!mapOpen);
            if (!mapOpen) compass.Refresh(local.CompassYaw, origin, markers);
            map.Refresh(local, currentMap, FinalBattle.Current ? currentMap : worldMap, markers);
            party.Refresh(local);
            abilities.Refresh(local);
            combo.Refresh(local.Combat, !mapOpen && !prompt.MenuOpen);
            prompt.Refresh(local, RealmSession.InRoom ? RealmSession.Current.GameplayDialogue : dialogue, trackedBoss, mapOpen);
        }

        private void RefreshQuestPath(bool visible, Vector3 feet)
        {
            if (!visible || !showGuide || !activePosition.HasValue)
            {
                foreach (var line in guideArrows) if (line) line.enabled = false;
                nextGuideRefresh = 0;
                return;
            }
            if (Time.unscaledTime < nextGuideRefresh) return;
            nextGuideRefresh = Time.unscaledTime + .25f;
            var mesh = UnityEngine.AI.NavMesh.AllAreas;
            if (!UnityEngine.AI.NavMesh.SamplePosition(feet, out var start, 2, mesh) ||
                !UnityEngine.AI.NavMesh.SamplePosition(activePosition.Value, out var goal, 8, mesh) ||
                !UnityEngine.AI.NavMesh.CalculatePath(start.position, goal.position, mesh, guidePath))
            {
                foreach (var line in guideArrows) if (line) line.enabled = false;
                return;
            }
            if (!guideMaterial)
            {
                var shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (!shader) return;
                guideMaterial = new Material(shader);
                guideMaterial.SetColor("_BaseColor", theme.gold);
                var holder = new GameObject("QuestPathGuide");
                holder.transform.SetParent(transform, false);
                for (int i = 0; i < guideArrows.Length; i++)
                {
                    var marker = new GameObject("Chevrón");
                    marker.transform.SetParent(holder.transform, false);
                    var line = marker.AddComponent<LineRenderer>();
                    line.sharedMaterial = guideMaterial;
                    line.positionCount = 3;
                    line.widthMultiplier = .07f;
                    line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    guideArrows[i] = line;
                }
            }
            int corners = guidePath.GetCornersNonAlloc(guideCorners);
            int placed = 0;
            float gap = 2.2f;
            for (int i = 1; i < corners && placed < guideArrows.Length; i++)
            {
                Vector3 segment = guideCorners[i] - guideCorners[i-1];
                float length = segment.magnitude;
                if (length < .005f) continue;
                Vector3 forward = segment / length;
                Vector3 side = Vector3.Cross(Vector3.up, forward).normalized * .37f;
                for (; gap <= length && placed < guideArrows.Length; gap += 2.2f)
                {
                    Vector3 p = guideCorners[i-1] + forward * gap;
                    if (UnityEngine.AI.NavMesh.SamplePosition(p, out var surface, .65f, mesh)) p = surface.position;
                    p += Vector3.up * .09f;
                    var line = guideArrows[placed++];
                    line.SetPosition(0, p - forward * .34f + side);
                    line.SetPosition(1, p + forward * .16f);
                    line.SetPosition(2, p - forward * .34f - side);
                    line.enabled = true;
                }
                gap -= length;
            }
            for (int i = placed; i < guideArrows.Length; i++) guideArrows[i].enabled = false;
        }

        private void RefreshWaypoint(bool visible, Vector3 origin)
        {
            waypoint.gameObject.SetActive(visible && activePosition.HasValue && (selected != null || travelGoal != null));
            if (!waypoint.gameObject.activeSelf) return;
            if (!waypointCamera) waypointCamera = Camera.main;
            if (!waypointCamera) return;

            Vector3 goal = activePosition.Value;
            Vector3 point = waypointCamera.WorldToViewportPoint(goal + Vector3.up * 2.1f);
            var viewport = new Vector2(point.x - .5f, point.y - .5f);
            if (point.z <= 0) viewport = -viewport;
            if (point.z <= 0 && viewport.sqrMagnitude < .0001f) viewport = Vector2.left;
            bool edge = point.z <= 0 || Mathf.Abs(viewport.x) > .37f || Mathf.Abs(viewport.y) > .34f;
            if (edge)
                viewport /= Mathf.Max(Mathf.Abs(viewport.x) / .37f, Mathf.Abs(viewport.y) / .34f);
            var size = ((RectTransform)transform).rect.size;
            waypoint.anchoredPosition = Vector2.Scale(viewport, size);
            string action = travelGoal ?? (selected.Status == QuestStatus.Ready ? "Entregar «" + selected.Title + "»" :
                selected.Status == QuestStatus.Available ? selected.Title :
                selected.Objectives[selected.ObjectiveIndex].Description);
            string symbol = edge ? (viewport.x < 0 ? "<" : ">") : selected?.Status == QuestStatus.Available ? "!" : "*";
            int meters = Mathf.RoundToInt(Vector3.Distance(origin, goal));
            if (meters == lastWaypointDistance && action == lastWaypointAction && symbol == lastWaypointSymbol) return;
            lastWaypointDistance = meters;
            lastWaypointAction = action;
            lastWaypointSymbol = symbol;
            waypointLabel.text = $"{symbol}  {action} · {meters} m";
        }

        private void CollectWorld(Vector3 position)
        {
            var campaign = QuestCampaign.Current;
            if (campaign != source)
            {
                if (source != null) source.Changed -= MarkQuestDirty;
                source = campaign;
                source.Changed += MarkQuestDirty;
                questDirty = true;
            }
            fixedMarkers.Clear();
            npcQuestStates.Clear();
            travelGoal = null;
            int nextRealm = NextIncompleteRealm(campaign);
            float score = float.MaxValue;
            string best = null;
            activePosition = null;
            foreach (var definition in campaign.HudDefinitions)
            {
                QuestStatus state = campaign.Status(definition.id);
                if (state == QuestStatus.Locked || state == QuestStatus.Rewarded ||
                    campaign.HudAnchor(definition, state) is not Vector3 place) continue;
                RegisterNpcQuest(campaign, definition, state);
                float distance = (position - place).sqrMagnitude;
                bool nextChapter = nextRealm >= 0 && definition.id == $"hist.{RealmCodes[nextRealm]}.1";
                if (state == QuestStatus.Available)
                {
                    AddWorld(place, 2);
                    if (definition.id != map.TrackedQuest && !nextChapter) continue;
                }
                float priority = definition.id == map.TrackedQuest ? -4 :
                    !definition.secondary && state == QuestStatus.Ready ? -3 :
                    !definition.secondary && state == QuestStatus.Active ? -2 : nextChapter ? -1 : distance + 6400;
                if (priority >= score) continue;
                score = priority;
                best = definition.id;
                activePosition = place;
            }
            if (best != trackedQuest || questDirty)
            {
                trackedQuest = best;
                campaign.TryGetQuestProgress(trackedQuest, out selected);
                questDirty = false;
            }

            if (nextRealm == -1 && (selected == null || selected.Secondary) &&
                (map.TrackedQuest == null || best != map.TrackedQuest))
            {
                foreach (var portal in portals)
                {
                    if (!portal || !portal.DestinationScene.EndsWith("/SantuarioFractura.unity", System.StringComparison.Ordinal)) continue;
                    activePosition = portal.transform.position;
                    travelGoal = "Entra al Santuario de la Fractura";
                    break;
                }
            }

            dialogue = null;
            trackedBoss = FinalBattle.Current ? FinalBattle.Current.HudGuardian : null;
            float bossDistance = 35f * 35f;
            foreach (var npc in npcs)
            {
                if (!npc) continue;
                if (!RealmSession.InRoom && dialogue == null) dialogue = npc.DialogueFor(local.Combat);
                if (!npc.VisibleBoss) continue;
                AddWorld(npc.transform.position, 7);
                float distance = (npc.transform.position - position).sqrMagnitude;
                if (distance >= bossDistance || FinalBattle.Current) continue;
                bossDistance = distance;
                trackedBoss = npc;
            }
            foreach (var node in activities)
                if (node && node.ActivityKind == WorldActivity.Kind.Beacon) AddWorld(node.transform.position, 3);
            foreach (var rift in rifts)
                if (rift && rift.HasVisibleFighters) AddWorld(rift.transform.position, 7);
            foreach (var gate in gates)
                if (gate) AddWorld(gate.transform.position, 4);
            foreach (var portal in portals)
                if (portal) AddWorld(portal.transform.position, 4);
        }

        private static int NextIncompleteRealm(QuestCampaign campaign)
        {
            for (int i = 0; i < RealmCodes.Length; ++i)
                if (!campaign.HasRegionalSeal((RegionalSeal)(1 << i), true)) return i;
            return -1;
        }

        private void RefreshSealBanner(bool visible)
        {
            var campaign = QuestCampaign.Current;
            int seals = 0;
            for (int i = 0; i < RealmCodes.Length; ++i)
                if (campaign.HasRegionalSeal((RegionalSeal)(1 << i), true)) seals |= 1 << i;
            int gained = previousSeals < 0 ? 0 : seals & ~previousSeals;
            previousSeals = seals;
            if (gained != 0)
            {
                int i = 0;
                while ((gained & (1 << i)) == 0) ++i;
                sealBanner.text = $"¡Sello de {RealmNames[i]} obtenido ({campaign.MajorSealCount}/4)!";
                sealBannerUntil = Time.unscaledTime + 5f;
            }
            sealBanner.transform.parent.gameObject.SetActive(visible && Time.unscaledTime < sealBannerUntil);
        }

        private void RegisterNpcQuest(QuestCampaign campaign, QuestDefinition quest, QuestStatus state)
        {
            var npc = campaign.FindQuestNpc(quest.giverId);
            if (npc && state == QuestStatus.Available) AddNpcIcon(npc, 1);
            if (npc && state == QuestStatus.Ready) AddNpcIcon(npc, 3);
            if (state != QuestStatus.Active) return;
            for (int i = campaign.ObjectiveIndex(quest.id); i < quest.objectives.Length; ++i)
            {
                var step = quest.objectives[i];
                if (step.eventType != QuestEvent.Talk && step.eventType != QuestEvent.Escort &&
                    step.eventType != QuestEvent.Purify && step.eventType != QuestEvent.Recruit) continue;
                npc = campaign.FindQuestNpc(step.targetId);
                if (npc && campaign.IsPendingQuestStep(quest, i)) AddNpcIcon(npc, 2);
            }
        }

        private void AddNpcIcon(RealmNpc npc, int state)
        {
            if (!npcQuestStates.TryGetValue(npc, out int old) || old < state) npcQuestStates[npc] = state;
        }

        private void RefreshNpcIcons(bool visible, Vector3 origin)
        {
            int count = 0;
            if (visible && waypointCamera)
            {
                Vector2 size = ((RectTransform)transform).rect.size;
                foreach (var item in npcQuestStates)
                {
                    if (count == npcQuestIcons.Length) break;
                    if (!item.Key || (item.Key.transform.position - origin).sqrMagnitude > 68 * 68) continue;
                    float height = item.Key.TryGetComponent<CapsuleCollider>(out var body) ? body.bounds.max.y + .28f :
                        item.Key.transform.position.y + 2.2f;
                    Vector3 p = item.Key.transform.position;
                    p.y = height;
                    Vector3 view = waypointCamera.WorldToViewportPoint(p);
                    if (view.z <= 0 || view.x < .025f || view.x > .975f || view.y < .03f || view.y > .97f) continue;
                    var icon = npcQuestIcons[count++];
                    var panel = (RectTransform)icon.transform.parent;
                    panel.anchoredPosition = Vector2.Scale(new Vector2(view.x - .5f, view.y - .5f), size);
                    icon.sprite = theme.markers[item.Value == 3 ? 6 : item.Value == 2 ? 0 : 2];
                    icon.color = item.Value == 3 ? theme.green : item.Value == 2 ? new Color(.48f,.92f,1) : theme.gold;
                    panel.gameObject.SetActive(true);
                }
            }
            for (int i = count; i < npcQuestIcons.Length; ++i) npcQuestIcons[i].transform.parent.gameObject.SetActive(false);
        }

        private void RefreshGoalEffect(bool visible)
        {
            bool show = visible && activePosition.HasValue;
            if (show && !goalBeam)
            {
                var shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (!shader) return;
                goalMaterial = new Material(shader);
                goalBeam = CreateGoalLine("Haz del objetivo", 2, false);
                goalRing = CreateGoalLine("Anillo del objetivo", 48, true);
                goalBeam.startWidth = .27f;
                goalBeam.endWidth = .02f;
                goalRing.widthMultiplier = .08f;
            }
            if (!goalBeam) return;
            goalBeam.enabled = goalRing.enabled = show;
            if (!show || activePosition is not Vector3 goal) return;
            if (Physics.Raycast(goal + Vector3.up, Vector3.down, out var floor, 5, 1, QueryTriggerInteraction.Ignore))
                goal.y = floor.point.y;
            goal += Vector3.up * .1f;
            float pulse = .5f + .5f * Mathf.Sin(Time.unscaledTime * 3.2f);
            goalMaterial.SetColor("_BaseColor", Color.Lerp(theme.gold, new Color(.49f,.91f,1), pulse * .55f));
            goalBeam.SetPosition(0, goal);
            goalBeam.SetPosition(1, goal + Vector3.up * 8);
            for (int i = 0; i < goalRing.positionCount; ++i)
            {
                float angle = 2 * Mathf.PI * i / goalRing.positionCount;
                goalRing.SetPosition(i, goal + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * (1 + .35f * pulse));
            }
        }

        private LineRenderer CreateGoalLine(string title, int points, bool loop)
        {
            var holder = new GameObject(title);
            holder.transform.SetParent(transform, false);
            var line = holder.AddComponent<LineRenderer>();
            line.sharedMaterial = goalMaterial;
            line.positionCount = points;
            line.loop = loop;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }

        private void AddWorld(Vector3 point, int kind)
        {
            foreach (var other in fixedMarkers)
                if (other.Kind == kind && (point - other.Position).sqrMagnitude < 9) return;
            fixedMarkers.Add(new MinimapMarker(point, kind));
        }
    }
}
