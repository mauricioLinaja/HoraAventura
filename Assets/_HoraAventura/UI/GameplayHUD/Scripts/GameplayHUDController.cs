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
        private string trackedQuest;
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
            compass.Show(!mapOpen);
            if (!mapOpen) compass.Refresh(local.CompassYaw, origin, markers);
            map.Refresh(local, currentMap, FinalBattle.Current ? currentMap : worldMap, markers);
            party.Refresh(local);
            abilities.Refresh(local);
            combo.Refresh(local.Combat, !mapOpen && !prompt.MenuOpen);
            prompt.Refresh(local, RealmSession.InRoom ? RealmSession.Current.GameplayDialogue : dialogue, trackedBoss, mapOpen);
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
            float score = float.MaxValue;
            string best = null;
            activePosition = null;
            foreach (var definition in campaign.HudDefinitions)
            {
                QuestStatus state = campaign.Status(definition.id);
                if (state == QuestStatus.Locked || state == QuestStatus.Rewarded ||
                    campaign.HudAnchor(definition, state) is not Vector3 place) continue;
                float distance = (position - place).sqrMagnitude;
                if (state == QuestStatus.Available)
                {
                    if (distance < 260 * 260) AddWorld(place, 2);
                    continue;
                }
                float priority = distance + (definition.secondary ? 6400 : 0);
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

        private void AddWorld(Vector3 point, int kind)
        {
            foreach (var other in fixedMarkers)
                if (other.Kind == kind && (point - other.Position).sqrMagnitude < 9) return;
            fixedMarkers.Add(new MinimapMarker(point, kind));
        }
    }
}
