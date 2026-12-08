using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    public sealed partial class RealmSession : MonoBehaviour
    {
        public const string RoomScene = "SalaMultijugador";
        public const string FirstRealm = "MundoOoo";
        public const int Capacity = 5;
        public static RealmSession Current { get; private set; }
        public static bool InRoom => Current && (Current.starting || Current.internetConnecting || Current.manager.IsListening);
        public static bool HasAuthority => !InRoom || Current.manager.IsServer;
        public static PlayerCombat LocalActor => Current && Current.local ? Current.local.Combat : null;

        private const string InputMessage = "hora.input.1";
        private const string FrameMessage = "hora.realm.10";
        private const string CampaignMessage = "hora.campaign.1";
        private const string DialogueMessage = "hora.dialogue.1";
        private readonly Dictionary<ulong, Peer> peers = new Dictionary<ulong, Peer>(Capacity);
        private readonly Dictionary<int, RealmPlayer> models = new Dictionary<int, RealmPlayer>(Capacity);
        private readonly Dictionary<string, RealmNpc> npcs = new Dictionary<string, RealmNpc>(384);
        private static readonly string[] CharacterLabels = { "Finn", "Jake", "BMO", "Dulce Princesa", "Rey Helado" };

        private sealed class Peer
        {
            public int slot;
            public string alias;
            public bool ready;
            public string lastLobby;
            public RealmInput input;
            public float heard;
            public string campaign;
            public string dialogue;
            public uint sequence;
            public uint edgeSequence;
        }

        private RealmNpc[] orderedNpcs = Array.Empty<RealmNpc>();
        private readonly RealmFrame worldFrame = new RealmFrame { players = new PlayerFrame[Capacity] };
        private RealmPlayer template, local;
        private NetworkManager manager;
        private UnityTransport transport;
        private ISession internet;
        private bool starting, changing, closing, lan;
        private bool internetConnecting, leaveAfterConnect;
        private byte[] secret;
        private int prefer, realm = -1;
        private bool connectedWorld;
        private const float InterestRadiusSquared = 110f * 110f;
        private const float NearInterestRadiusSquared = 22f * 22f;
        private const int WorldPayloadCapacity = 32768;
        private float sendAt;
        private uint sequence, received, inputSequence;
        private RealmInput pending;
        private DialogueFrame dialogue;
        internal DialogueFrame GameplayDialogue => dialogue;
        internal static bool TryGetActor(int slot, out RealmPlayer player)
        {
            player = null;
            return Current && Current.models.TryGetValue(slot, out player) && player;
        }
        internal string GameplayAlias(int slot)
        {
            foreach (var player in LobbyView.players)
                if (player.slot == slot) return player.alias;
            return null;
        }
        public string RoomCode { get; private set; } = "";
        public string StatusText { get; private set; } = "";
        internal double GameClock => manager.ServerTime.Time;
        public int PlayerCount => models.Count;
        public bool IsHost => manager && manager.IsHost;

        private void Awake()
        {
            if (Current && Current != this)
            {
                Destroy(gameObject);
                return;
            }

            Current = this;
            DontDestroyOnLoad(gameObject);
            Application.runInBackground = true;
            transport = gameObject.AddComponent<UnityTransport>();
            transport.MaxPayloadSize = WorldPayloadCapacity;
            manager = gameObject.AddComponent<NetworkManager>();
            manager.NetworkConfig = new NetworkConfig
            {
                NetworkTransport = transport,
                ConnectionApproval = true,
                EnableSceneManagement = true,
                TickRate = 30,
                PlayerPrefab = null,
                ProtocolVersion = 11
            };
            manager.ConnectionApprovalCallback += Approve;
            manager.OnServerStarted += RegisterServer;
            manager.OnClientStarted += RegisterClient;
            manager.OnClientDisconnectCallback += Disconnected;
            SceneManager.sceneLoaded += SceneLoaded;
        }

        private void OnDestroy()
        {
            if (Current != this) return;
            SceneManager.sceneLoaded -= SceneLoaded;
            Current = null;
        }

        public bool OpenLan(string address, ushort port, int preference = 0)
        {
            if (InRoom || closing || !IPAddress.TryParse(address, out var ip) || !IsPrivate(ip) || port == 0) return false;
            var bytes = new byte[14];
            Buffer.BlockCopy(ip.GetAddressBytes(), 0, bytes, 0, 4);
            bytes[4] = (byte)(port >> 8);
            bytes[5] = (byte)port;
            secret = new byte[8];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(secret);
            Buffer.BlockCopy(secret, 0, bytes, 6, 8);
            RoomCode = "L-" + Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            lan = true;
            Prepare(preference);
            transport.SetConnectionData(address, port, address);
            if (manager.StartHost()) return true;
            Failed("No se pudo abrir la sala local.");
            return false;
        }

        public bool JoinLan(string code, int preference = 0)
        {
            if (InRoom || closing || code?.Length != 21 || !code.StartsWith("L-", StringComparison.Ordinal)) return false;
            byte[] data;
            try { data = Convert.FromBase64String(code.Substring(2).Replace('-', '+').Replace('_', '/') + "="); }
            catch (FormatException) { return false; }
            if (data.Length != 14) return false;
            var address = new IPAddress(new byte[] { data[0], data[1], data[2], data[3] });
            ushort port = (ushort)((data[4] << 8) | data[5]);
            if (!IsPrivate(address) || port == 0) return false;
            lan = true;
            Prepare(preference);
            var ticket = new byte[9];
            ticket[0] = (byte)prefer;
            Buffer.BlockCopy(data, 6, ticket, 1, 8);
            manager.NetworkConfig.ConnectionData = ticket;
            transport.SetConnectionData(address.ToString(), port);
            if (manager.StartClient()) return true;
            Failed("No se pudo conectar a la sala local.");
            return false;
        }

        public Task OpenInternet() => ConnectInternet(null);

        public Task JoinInternet(string code) => string.IsNullOrWhiteSpace(code)
            ? Task.CompletedTask : ConnectInternet(code.Trim().ToUpperInvariant());

        private async Task ConnectInternet(string code)
        {
            if (InRoom || closing || !CloudReady()) return;
            lan = false;
            internetConnecting = true;
            Prepare(prefer);
            string error = null;
            try
            {
                await Authenticate();
                internet = code == null
                    ? await MultiplayerService.Instance.CreateSessionAsync(
                        new SessionOptions { MaxPlayers = Capacity, IsPrivate = true }.WithRelayNetwork())
                    : await MultiplayerService.Instance.JoinSessionByCodeAsync(code);
                RoomCode = internet.Code;
            }
            catch (Exception e)
            {
                string action = code == null ? "crear la sala en Internet" : "acceder a la sala";
                error = "No se pudo " + action + " (" + e.GetType().Name + ").";
            }
            finally
            {
                internetConnecting = false;
            }

            if (!leaveAfterConnect && error == null) return;
            leaveAfterConnect = false;
            await Leave();
            if (error != null) StatusText = error;
        }

        private bool CloudReady()
        {
            if (!string.IsNullOrEmpty(Application.cloudProjectId)) return true;
            StatusText = "Vincula Hora Aventura a Unity Cloud para abrir salas por Internet.";
            return false;
        }

        private static async Task Authenticate()
        {
            await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        private void Prepare(int preference)
        {
            prefer = Mathf.Clamp(preference, 0, Capacity - 1);
            StatusText = "Conectando…";
            manager.NetworkConfig.ConnectionData = new[] { (byte)prefer };
            starting = true;
            changing = false;
            sequence = received = inputSequence = 0;
            QuestCampaign.BeginSession();
        }

        private void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            bool host = request.ClientNetworkId == NetworkManager.ServerClientId;
            int wanted = host ? prefer : request.Payload.Length > 0 ? request.Payload[0] : 0;
            bool proof = host || !lan || request.Payload.Length == 9 && secret != null &&
                CryptographicOperations.FixedTimeEquals(new ReadOnlySpan<byte>(request.Payload, 1, 8), secret);
            var slot = AvailableSlot(wanted);
            response.Approved = proof && slot >= 0 && !closing && lobbyLaunchTime <= 0;
            response.CreatePlayerObject = false;
            if (response.Approved)
            {
                peers[request.ClientNetworkId] = new Peer { slot = slot, alias = host ? localAlias : "" };
                InvalidateLobby();
            }
            else response.Reason = !proof ? "Código incorrecto." : "Sala llena o cerrada.";
        }

        private int AvailableSlot(int preferred)
        {
            if (preferred >= 0 && preferred < Capacity && peers.Values.All(p => p.slot != preferred)) return preferred;
            for (int i = 0; i < Capacity; i++) if (peers.Values.All(p => p.slot != i)) return i;
            return -1;
        }

        private void RegisterServer()
        {
            starting = false;
            QuestCampaign.BeginSession();
            if (!peers.ContainsKey(NetworkManager.ServerClientId)) peers.Add(NetworkManager.ServerClientId, new Peer { slot = AvailableSlot(prefer), alias = localAlias });
            manager.SceneManager.SetClientSynchronizationMode(LoadSceneMode.Single);
            manager.SceneManager.OnLoadEventCompleted += (_, _, _, _) => changing = false;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(InputMessage, ReceiveInput);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(MapTravelMessage, ReceiveMapTravel);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(LobbyInput, ReceiveLobbyInput);
            StatusText = "Sala abierta";
        }

        private void RegisterClient()
        {
            starting = false;
            if (manager.IsServer) return;
            manager.CustomMessagingManager.RegisterNamedMessageHandler(LobbyState, ReceiveLobby);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(FrameMessage, ReceiveWorld);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(CampaignMessage, ReceiveCampaign);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(DialogueMessage, ReceiveDialogue);
            manager.CustomMessagingManager.RegisterNamedMessageHandler(VisualMessage, ReceiveEffect);
        }

        private async void Disconnected(ulong id)
        {
            if (manager.IsServer)
            {
                if (InLobby && lobbyLaunchTime > 0) AbortLaunch();
                if (peers.Remove(id, out var peer))
                {
                    if (models.Remove(peer.slot, out var actor)) Destroy(actor.gameObject);
                    InvalidateLobby();
                }
                return;
            }
            if (id != manager.LocalClientId && manager.IsConnectedClient || closing) return;
            var reason = manager.DisconnectReason;
            await Leave();
            StatusText = string.IsNullOrEmpty(reason) ? "El Host cerró la sala o se perdió la conexión." : reason;
        }

        public async Task Leave()
        {
            if (closing) return;
            if (internetConnecting)
            {
                leaveAfterConnect = true;
                StatusText = "Cerrando la conexión…";
                return;
            }
            closing = true;
            if (internet != null)
            {
                var session = internet;
                internet = null;
                try { await session.LeaveAsync(); }
                catch (Exception) { StatusText = "Se cerró la conexión local."; }
            }
            if (manager.IsListening) manager.Shutdown();
            while (manager.ShutdownInProgress) await Task.Yield();
            starting = changing = false;
            ResetLobby();
            peers.Clear();
            models.Clear();
            npcs.Clear();
            RoomCode = "";
            local = null;
            QuestCampaign.BeginSession();
            if (SceneManager.GetActiveScene().name != RoomScene) SceneManager.LoadScene(RoomScene);
            closing = false;
        }

        private void Failed(string reason)
        {
            starting = changing = false;
            ResetLobby();
            peers.Clear();
            RoomCode = "";
            StatusText = reason;
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!InRoom) return;
            realm = scene.buildIndex;
            connectedWorld = scene.name == FirstRealm;
            sendAt = 0;
            local = null;
            template = null;
            received = 0;
            pending = default;
            dialogue = null;
            models.Clear();
            npcs.Clear();
            foreach (var peer in peers.Values)
            {
                peer.input = default;
                peer.heard = 0f;
                peer.dialogue = null;
            }

            foreach (var root in scene.GetRootGameObjects())
            {
                var actor = root.GetComponentInChildren<RealmPlayer>();
                if (actor) template = actor;
                foreach (var npc in root.GetComponentsInChildren<RealmNpc>()) npcs.Add(npc.NpcId, npc);
            }
            orderedNpcs = npcs.Values.OrderBy(n => n.NpcId, StringComparer.Ordinal).ToArray();
            worldFrame.npcs = new NpcFrame[orderedNpcs.Length];
            if (template) template.gameObject.SetActive(false);
        }

        private RealmPlayer Actor(int slot, bool isLocal, bool authority)
        {
            if (models.TryGetValue(slot, out var actor)) return actor;
            actor = Instantiate(template);
            actor.gameObject.name = $"Jugador · {CharacterLabels[slot]}";
            actor.gameObject.SetActive(true);
            actor.ConfigureOnline(slot, isLocal, authority);
            if (authority && !isLocal && local && connectedWorld)
            {
                Vector3 origin = local.transform.position;
                Vector3 spacing = Quaternion.Euler(0, slot * 72f, 0) * Vector3.forward * 2.2f;
                actor.TravelToBeacon(origin + spacing);
            }
            models.Add(slot, actor);
            if (isLocal) local = actor;
            return actor;
        }

        public void Travel(GameObject actor, RealmPortal portal)
        {
            if (!manager.IsHost || changing || !local || actor != local.gameObject ||
                (portal.transform.position - actor.transform.position).sqrMagnitude > 4f * 4f ||
                !portal.gameObject.activeInHierarchy) return;
            LoadRealm(System.IO.Path.GetFileNameWithoutExtension(portal.DestinationScene));
        }

        private void LoadRealm(string name)
        {
            var result = manager.SceneManager.LoadScene(name, LoadSceneMode.Single);
            changing = result == SceneEventProgressStatus.Started;
            if (!changing && InLobby) AbortLaunch();
            if (!changing) StatusText = "No se pudo viajar en este momento.";
        }

        private void Update()
        {
            if (closing || !manager.IsListening) return;
            if (InLobby) { TickLobby(); return; }
            if (manager.IsServer)
            {
                if (!template || changing) return;
                foreach (var client in manager.ConnectedClientsIds)
                {
                    if (!peers.TryGetValue(client, out var peer)) continue;
                    var actor = Actor(peer.slot, client == NetworkManager.ServerClientId, true);
                    bool active = Time.unscaledTime - peer.heard < .45f;
                    actor.Simulate(actor == local ? actor.ReadFrame() : active ? peer.input : default, Time.deltaTime);
                    peer.input.Buttons &= PlayerButtons.Sprint;
                    if (changing) break;
                }
                if (changing || Time.unscaledTime < sendAt) return;
                sendAt += connectedWorld ? 1f / 30f : .08f;
                sendAt = Mathf.Max(sendAt, Time.unscaledTime);
                Publish();
            }
            else if (local && manager.IsConnectedClient)
            {
                var sample = local.ReadFrame();
                pending.Move = sample.Move;
                pending.Yaw = sample.Yaw;
                pending.Buttons = (pending.Buttons & ~PlayerButtons.Sprint) | sample.Buttons;
                if (Time.unscaledTime < sendAt) return;
                sendAt = Time.unscaledTime + .05f;
                SendInput(pending);
                pending.Buttons = PlayerButtons.None;
            }
        }

        private void SendInput(RealmInput input)
        {
            using var writer = new FastBufferWriter(24, Allocator.Temp);
            writer.WriteValueSafe(realm);
            writer.WriteValueSafe(++inputSequence);
            writer.WriteValueSafe(input.Move.x);
            writer.WriteValueSafe(input.Move.y);
            writer.WriteValueSafe(input.Yaw);
            writer.WriteValueSafe((ushort)input.Buttons);
            var delivery = (input.Buttons & ~PlayerButtons.Sprint) != 0 ? NetworkDelivery.ReliableSequenced : NetworkDelivery.UnreliableSequenced;
            manager.CustomMessagingManager.SendNamedMessage(InputMessage, NetworkManager.ServerClientId, writer, delivery);
        }

        private const string MapTravelMessage = "hora.map.travel.1";

        internal static void RequestMapTravel(byte destination)
        {
            var session = Current;
            if (!InRoom)
            {
                if (LocalActor && LocalActor.TryGetComponent<RealmPlayer>(out var localPlayer))
                    TravelFromMap(localPlayer, destination);
                else
                    foreach (var actor in PlayerCombat.ActivePlayers)
                        if (actor && actor.TryGetComponent<RealmPlayer>(out localPlayer) && localPlayer.IsLocal)
                        { TravelFromMap(localPlayer, destination); break; }
                return;
            }
            if (session.manager.IsServer) TravelFromMap(session.local, destination);
            else
            {
                using var writer = new FastBufferWriter(1, Allocator.Temp);
                writer.WriteValueSafe(destination);
                session.manager.CustomMessagingManager.SendNamedMessage(MapTravelMessage,
                    NetworkManager.ServerClientId, writer, NetworkDelivery.ReliableSequenced);
            }
        }

        private void ReceiveMapTravel(ulong sender, FastBufferReader reader)
        {
            if (changing || !connectedWorld || !manager.IsServer || !peers.TryGetValue(sender, out var peer) ||
                !models.TryGetValue(peer.slot, out var actor) || !reader.TryBeginRead(1)) return;
            reader.ReadValue(out byte destination);
            TravelFromMap(actor, destination);
        }

        private static void TravelFromMap(RealmPlayer player, byte destination)
        {
            if (!player || !player.Combat || player.Combat.Health.Depleted ||
                SceneManager.GetActiveScene().name != FirstRealm) return;
            if (destination >= 4)
            {
                int slot = destination - 4;
                if (slot < Capacity && TryGetActor(slot, out var teammate) && teammate && teammate != player)
                    player.TravelToBeacon(teammate.transform.position - teammate.transform.forward * 2);
                return;
            }
            foreach (var node in FindObjectsByType<WorldActivity>())
            {
                if (node.ActivityKind != WorldActivity.Kind.Beacon || node.Index != destination) continue;
                player.TravelToBeacon(node.transform.position + node.transform.forward * 1.65f);
                return;
            }
        }

        private void ReceiveInput(ulong sender, FastBufferReader reader)
        {
            if (!manager.IsServer || changing || !peers.TryGetValue(sender, out var peer) || !reader.TryBeginRead(22)) return;
            reader.ReadValueSafe(out int scene);
            reader.ReadValueSafe(out uint number);
            reader.ReadValueSafe(out float horizontal);
            reader.ReadValueSafe(out float vertical);
            reader.ReadValueSafe(out float yaw);
            reader.ReadValueSafe(out ushort buttons);
            if (scene != realm || !float.IsFinite(horizontal) || !float.IsFinite(vertical) || !float.IsFinite(yaw)) return;
            // Edge actions use reliable delivery. A newer movement sample may arrive first.
            var edges = (PlayerButtons)(buttons & 2046);
            if (edges != PlayerButtons.None)
            {
                if (number <= peer.edgeSequence) edges = PlayerButtons.None;
                else peer.edgeSequence = number;
            }
            if (number <= peer.sequence)
            {
                if (edges != PlayerButtons.None && peer.sequence - number <= 8) peer.input.Buttons |= edges;
                return;
            }
            peer.sequence = number;
            peer.heard = Time.unscaledTime;
            peer.input.Move = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
            peer.input.Yaw = Mathf.Repeat(yaw, 360f);
            peer.input.Buttons = (peer.input.Buttons & ~PlayerButtons.Sprint) | (PlayerButtons)(buttons & 1) | edges;
        }

        private void Publish()
        {
            var frame = worldFrame;
            frame.realm = realm;
            frame.sequence = ++sequence;
            frame.playerCount = 0;
            foreach (var player in models.Values) frame.players[frame.playerCount++] = player.CaptureFrame();
            for (int i = 0; i < orderedNpcs.Length; i++) frame.npcs[i] = orderedNpcs[i].CaptureFrame();
            var campaign = QuestCampaign.Current.ExportSnapshot();
            foreach (var client in manager.ConnectedClientsIds)
            {
                if (!peers.TryGetValue(client, out var peer) || !models.TryGetValue(peer.slot, out var actor)) continue;
                DialogueFrame privateDialogue = null;
                foreach (var npc in orderedNpcs)
                {
                    privateDialogue = npc.DialogueFor(actor.Combat);
                    if (privateDialogue != null) break;
                }
                if (client == NetworkManager.ServerClientId)
                {
                    dialogue = privateDialogue;
                    continue;
                }
                frame.ownSlot = peer.slot;
                SendWorld(client, frame, actor.transform.position);
                if (campaign != peer.campaign)
                {
                    SendJson(CampaignMessage, client, campaign);
                    peer.campaign = campaign;
                }
                string line = privateDialogue == null ? "" : JsonUtility.ToJson(privateDialogue);
                if (line == peer.dialogue) continue;
                SendJson(DialogueMessage, client, line);
                peer.dialogue = line;
            }
        }

        private void SendJson(string message, ulong to, string json)
        {
            using var writer = new FastBufferWriter(sizeof(int) + json.Length * sizeof(char), Allocator.Temp);
            writer.WriteValueSafe(json);
            manager.CustomMessagingManager.SendNamedMessage(message, to, writer, NetworkDelivery.ReliableFragmentedSequenced);
        }

        private bool ReadHost(ulong sender, FastBufferReader reader, out string json)
        {
            json = null;
            if (manager.IsServer || sender != NetworkManager.ServerClientId || reader.Length > 32768) return false;
            reader.ReadValueSafe(out json);
            return true;
        }

        private void SendWorld(ulong client, RealmFrame frame, Vector3 viewer)
        {
            using var writer = new FastBufferWriter(1024, Allocator.Temp, WorldPayloadCapacity);
            writer.WriteValueSafe(frame.realm);
            writer.WriteValueSafe(frame.sequence);
            writer.WriteValueSafe((byte)frame.ownSlot);
            writer.WriteValueSafe((byte)frame.playerCount);
            for (int i = 0; i < frame.playerCount; i++)
            {
                var player = frame.players[i];
                writer.WriteValueSafe((byte)player.slot);
                writer.WriteValueSafe((ushort)player.health);
                writer.WriteValueSafe((ushort)player.maxHealth);
                writer.WriteValueSafe((byte)player.charges);
                writer.WriteValueSafe(player.energy);
                writer.WriteValueSafe(player.downed);
                WriteMotion(writer, player.motion);
                writer.WriteValueSafe(player.basic);
                writer.WriteValueSafe(player.special);
                writer.WriteValueSafe(player.ability);
                writer.WriteValueSafe(player.ultimate);
                writer.WriteValueSafe(player.action);
            }
            int countPosition = writer.Position;
            writer.WriteValueSafe((ushort)0);
            ushort npcCount = 0;
            for (int i = 0; i < frame.npcs.Length; i++)
            {
                var npc = frame.npcs[i];
                if (connectedWorld)
                {
                    float distance = (npc.motion.position - viewer).sqrMagnitude;
                    uint lane = frame.sequence + (uint)i;
                    if (distance > InterestRadiusSquared)
                    {
                        if (!orderedNpcs[i].KeepsWorldState || lane % 12u != 0u) continue;
                    }
                    else if (distance > NearInterestRadiusSquared && lane % 3u != 0u) continue;
                }
                writer.WriteValueSafe((ushort)i);
                ++npcCount;
                writer.WriteValueSafe((byte)npc.state);
                writer.WriteValueSafe((ushort)npc.health);
                writer.WriteValueSafe((ushort)npc.maximum);
                writer.WriteValueSafe(npc.phase);
                writer.WriteValueSafe(npc.windup);
                writer.WriteValueSafe(npc.secondForm);
                writer.WriteValueSafe(npc.riftActive);
                if (npc.phase != 0 && npc.windup) writer.WriteValueSafe(npc.warning);
                WriteMotion(writer, npc.motion);
            }
            int afterNpcs = writer.Position;
            writer.Seek(countPosition);
            writer.WriteValueSafe(npcCount);
            writer.Seek(afterNpcs);
            var battle = FinalBattle.Current;
            writer.WriteValueSafe(battle != null);
            if (battle)
            {
                var state = battle.Capture();
                writer.WriteValueSafe(state.initialized);
                writer.WriteValueSafe(state.stage);
                writer.WriteValueSafe(state.changedAt);
                writer.WriteValueSafe(state.roster);
            }
            // Leave room for NGO and transport headers on the ordinary unreliable path.
            var delivery = writer.Length <= 1024
                ? NetworkDelivery.UnreliableSequenced : NetworkDelivery.ReliableFragmentedSequenced;
            manager.CustomMessagingManager.SendNamedMessage(FrameMessage, client, writer, delivery);
        }

        private static void WriteMotion(FastBufferWriter writer, MotionFrame motion)
        {
            writer.WriteValueSafe(motion.position);
            writer.WriteValueSafe(motion.yaw);
            writer.WriteValueSafe(motion.pose);
            writer.WriteValueSafe(motion.normalized);
            writer.WriteValueSafe(motion.pitch);
        }

        private static MotionFrame ReadMotion(FastBufferReader reader)
        {
            reader.ReadValueSafe(out Vector3 position);
            reader.ReadValueSafe(out float yaw);
            reader.ReadValueSafe(out int pose);
            reader.ReadValueSafe(out float normalized);
            reader.ReadValueSafe(out float pitch);
            return new MotionFrame { position = position, yaw = yaw, pose = pose, normalized = normalized, pitch = pitch };
        }

        private void ReceiveWorld(ulong sender, FastBufferReader reader)
        {
            if (!template || manager.IsServer || sender != NetworkManager.ServerClientId) return;
            reader.ReadValueSafe(out int scene);
            reader.ReadValueSafe(out uint frameNumber);
            if (scene != realm || frameNumber <= received) return;
            reader.ReadValueSafe(out byte ownSlot);
            reader.ReadValueSafe(out byte count);
            if (ownSlot >= Capacity || count > Capacity) return;
            received = frameNumber;
            int visible = 0;
            for (int i = 0; i < count; i++)
            {
                reader.ReadValueSafe(out byte slot);
                reader.ReadValueSafe(out ushort health);
                reader.ReadValueSafe(out ushort maxHealth);
                reader.ReadValueSafe(out byte charges);
                reader.ReadValueSafe(out float energy);
                reader.ReadValueSafe(out bool downed);
                var motion = ReadMotion(reader);
                reader.ReadValueSafe(out float basic);
                reader.ReadValueSafe(out float special);
                reader.ReadValueSafe(out float ability);
                reader.ReadValueSafe(out float ultimate);
                reader.ReadValueSafe(out string action);
                if (slot >= Capacity) return;
                visible |= 1 << slot;
                Actor(slot, slot == ownSlot, false).ApplyFrame(new PlayerFrame
                {
                    slot = slot, health = health, motion = motion, action = action, downed = downed, maxHealth = maxHealth, charges = charges, energy = energy,
                    basic = basic, special = special, ability = ability, ultimate = ultimate
                });
            }
            for (int slot = 0; slot < Capacity; slot++)
            {
                if ((visible & (1 << slot)) == 0 && models.Remove(slot, out var old)) Destroy(old.gameObject);
            }
            reader.ReadValueSafe(out ushort npcCount);
            if (npcCount > orderedNpcs.Length) return;
            for (int i = 0; i < npcCount; i++)
            {
                reader.ReadValueSafe(out ushort npcIndex);
                if (npcIndex >= orderedNpcs.Length) return;
                reader.ReadValueSafe(out byte state);
                reader.ReadValueSafe(out ushort health);
                reader.ReadValueSafe(out ushort maximum);
                reader.ReadValueSafe(out byte phase);
                reader.ReadValueSafe(out bool windup);
                reader.ReadValueSafe(out bool secondForm);
                reader.ReadValueSafe(out bool riftActive);
                Vector3 warning = default;
                if (phase != 0 && windup) reader.ReadValueSafe(out warning);
                var motion = ReadMotion(reader);
                orderedNpcs[npcIndex].ApplyFrame(new NpcFrame { state = state, health = health, maximum = maximum,
                    phase = phase, warning = warning, windup = windup, secondForm = secondForm, riftActive = riftActive, motion = motion });
            }
            reader.ReadValueSafe(out bool final);
            if (final)
            {
                reader.ReadValueSafe(out bool initialized);
                reader.ReadValueSafe(out byte stage);
                reader.ReadValueSafe(out double changedAt);
                reader.ReadValueSafe(out uint roster);
                var battle = FinalBattle.Current;
                if (battle) battle.Apply(new FinalBattleFrame
                {
                    initialized = initialized, stage = stage, changedAt = changedAt, roster = roster
                });
            }
        }

        private void ReceiveCampaign(ulong sender, FastBufferReader reader)
        {
            if (ReadHost(sender, reader, out var json)) QuestCampaign.Current.ApplySnapshot(json);
        }

        private void ReceiveDialogue(ulong sender, FastBufferReader reader)
        {
            if (ReadHost(sender, reader, out var json)) dialogue = json.Length == 0 ? null : JsonUtility.FromJson<DialogueFrame>(json);
        }

        private static bool IsPrivate(IPAddress ip)
        {
            if (ip.AddressFamily != AddressFamily.InterNetwork) return false;
            var b = ip.GetAddressBytes();
            return b[0] == 127 || b[0] == 10 || b[0] == 192 && b[1] == 168 ||
                b[0] == 172 && b[1] >= 16 && b[1] < 32;
        }

        private static string LanAddress() => NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up).SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Select(a => a.Address).FirstOrDefault(a => IsPrivate(a) && !IPAddress.IsLoopback(a))?.ToString() ?? "127.0.0.1";

    }
}
