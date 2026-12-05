using System;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    public sealed partial class RealmSession
    {
        private const string LobbyInput = "hora.lobby.input.2";
        private const string LobbyState = "hora.lobby.state.2";
        public const double CinematicDuration = 3.6;
        public static bool InLobby => SceneManager.GetActiveScene().name == RoomScene;
        internal static string HeroName(int slot) => CharacterLabels[slot];

        [Serializable]
        internal sealed class LobbyPlayer
        {
            public int slot;
            public string alias;
            public bool ready, host, own;
        }

        [Serializable]
        internal sealed class LobbySnapshot
        {
            public LobbyPlayer[] players = Array.Empty<LobbyPlayer>();
            public double launchTime;
        }

        private LobbySnapshot remoteLobby = new LobbySnapshot();
        private LobbySnapshot hostLobby;
        private int hostLobbyConnections = -1;
        private bool lobbyChanged = true;
        private double lobbyLaunchTime;
        private bool sentAlias;
        private string localAlias = "";
        private float lobbySendAt;

        internal int PreferredHero => prefer;
        internal bool IsConnectedToRoom => manager && manager.IsConnectedClient;
        internal double LobbyClock => manager.ServerTime.Time;
        internal LobbySnapshot LobbyView
        {
            get
            {
                if (!IsHost) return remoteLobby;
                int connections = manager.ConnectedClientsIds.Count;
                if (hostLobby == null || hostLobbyConnections != connections)
                {
                    hostLobby = SnapshotFor(NetworkManager.ServerClientId);
                    hostLobbyConnections = connections;
                }
                return hostLobby;
            }
        }

        private void InvalidateLobby()
        {
            hostLobby = null;
            lobbyChanged = true;
        }
        internal bool CanLaunch => IsHost && InLobby && !changing && !closing &&
            !internetConnecting && lobbyLaunchTime <= 0 && peers.Count > 0 &&
            peers.Count == manager.ConnectedClientsIds.Count && peers.Values.All(p => p.ready);

        internal void SetLobbyAlias(string value)
        {
            localAlias = CleanAlias(value);
            sentAlias = false;
            if (!IsHost || !InLobby || lobbyLaunchTime > 0) return;
            if (peers.TryGetValue(NetworkManager.ServerClientId, out var host) && host.alias != localAlias)
            {
                host.alias = localAlias;
                InvalidateLobby();
            }
        }

        internal void ChooseHero(int slot)
        {
            if (slot < 0 || slot >= Capacity || !InLobby) return;
            if (!InRoom) { prefer = slot; return; }
            RequestLobby(1, slot);
        }

        internal void SetReady(bool ready) => RequestLobby(2, ready ? 1 : 0);
        internal bool OpenLocalRoom() => OpenLan(LanAddress(), 7777, prefer);
        internal bool JoinLocalRoom(string code) => JoinLan(code, prefer);
        internal static void PlayOffline()
        {
            if (InRoom) return;
            if (Current) RealmPlayer.ChooseOfflineHero(Current.prefer);
            SceneManager.LoadScene(FirstRealm);
        }

        internal bool LaunchLobby()
        {
            if (!CanLaunch) return false;
            // Give all connected clients the same start timestamp before Timeline plays.
            lobbyLaunchTime = LobbyClock + .65;
            InvalidateLobby();
            PublishLobby();
            return true;
        }

        private void AbortLaunch()
        {
            lobbyLaunchTime = 0;
            InvalidateLobby();
            StatusText = "La partida se detuvo. Confirmen que están listos.";
        }

        private void ResetLobby()
        {
            lobbyLaunchTime = 0;
            lobbySendAt = 0f;
            sentAlias = false;
            remoteLobby = new LobbySnapshot();
            lobbyPublishConnections = -1;
            InvalidateLobby();
        }

        private static string CleanAlias(string value) => string.IsNullOrEmpty(value) ? "" :
            new string(value.Where(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-').Take(18).ToArray()).Trim();

        private void RequestLobby(byte action, int value)
        {
            if (!InLobby || !IsConnectedToRoom || closing) return;
            if (IsHost)
            {
                ApplyLobby(NetworkManager.ServerClientId, action, value, localAlias);
                return;
            }
            using var writer = new FastBufferWriter(64, Allocator.Temp);
            writer.WriteValueSafe(action);
            writer.WriteValueSafe((byte)value);
            writer.WriteValueSafe(action == 0 ? localAlias : "");
            manager.CustomMessagingManager.SendNamedMessage(LobbyInput, NetworkManager.ServerClientId,
                writer, NetworkDelivery.ReliableSequenced);
        }

        private void ReceiveLobbyInput(ulong sender, FastBufferReader reader)
        {
            if (!manager.IsServer || !InLobby || reader.Length < 6 || reader.Length > 64) return;
            reader.ReadValueSafe(out byte action);
            reader.ReadValueSafe(out byte value);
            string alias = "";
            if (action == 0)
            {
                int position = reader.Position;
                reader.ReadValueSafe(out int length);
                if (length < 0 || length > 18 || reader.Length != position + sizeof(int) + length * sizeof(char)) return;
                reader.Seek(position);
                reader.ReadValueSafe(out alias);
            }
            ApplyLobby(sender, action, value, alias);
        }

        private void ApplyLobby(ulong sender, byte action, int value, string alias)
        {
            if (closing || changing || lobbyLaunchTime > 0 || !peers.TryGetValue(sender, out var player)) return;
            switch (action)
            {
                case 0:
                    string cleanAlias = CleanAlias(alias);
                    if (player.alias == cleanAlias) return;
                    player.alias = cleanAlias;
                    break;
                case 1:
                    if (value < 0 || value >= Capacity || peers.Values.Any(p => p != player && p.slot == value)) return;
                    if (player.slot == value) return;
                    player.slot = value;
                    player.ready = false;
                    if (IsHost && sender == NetworkManager.ServerClientId) prefer = value;
                    break;
                case 2:
                    if (value > 1 || player.ready == (value == 1)) return;
                    player.ready = value == 1;
                    break;
                default:
                    return;
            }
            InvalidateLobby();
        }

        private LobbySnapshot SnapshotFor(ulong viewer)
        {
            var players = manager.ConnectedClientsIds.Where(peers.ContainsKey).Select(id =>
            {
                var player = peers[id];
                return new LobbyPlayer
                {
                    slot = player.slot, ready = player.ready, own = id == viewer,
                    host = id == NetworkManager.ServerClientId,
                    alias = string.IsNullOrEmpty(player.alias) ? $"Jugador {player.slot + 1}" : player.alias
                };
            }).OrderByDescending(p => p.own).ThenBy(p => p.slot).ToArray();
            return new LobbySnapshot { players = players, launchTime = lobbyLaunchTime };
        }

        private int lobbyPublishConnections = -1;

        private void PublishLobby()
        {
            int connections = manager.ConnectedClientsIds.Count;
            if (!lobbyChanged && connections == lobbyPublishConnections) return;
            lobbyChanged = false;
            lobbyPublishConnections = connections;
            foreach (ulong id in manager.ConnectedClientsIds)
            {
                if (id == NetworkManager.ServerClientId || !peers.TryGetValue(id, out var player)) continue;
                string json = JsonUtility.ToJson(SnapshotFor(id));
                if (player.lastLobby == json) continue;
                SendJson(LobbyState, id, json);
                player.lastLobby = json;
            }
        }

        private void ReceiveLobby(ulong sender, FastBufferReader reader)
        {
            if (!InLobby || !ReadHost(sender, reader, out string json)) return;
            var snapshot = JsonUtility.FromJson<LobbySnapshot>(json);
            if (snapshot != null && snapshot.players != null) remoteLobby = snapshot;
        }

        private void TickLobby()
        {
            if (manager.IsServer)
            {
                if (changing) return;
                if (lobbyLaunchTime > 0 && LobbyClock >= lobbyLaunchTime + CinematicDuration)
                {
                    lobbyLaunchTime = 0;
                    InvalidateLobby();
                    LoadRealm(FirstRealm);
                }
                else if (Time.unscaledTime >= lobbySendAt)
                {
                    lobbySendAt = Time.unscaledTime + .12f;
                    PublishLobby();
                }
            }
            else if (IsConnectedToRoom && !sentAlias)
            {
                RequestLobby(0, 0);
                sentAlias = true;
            }
        }
    }
}
