using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    public sealed partial class RealmSession
    {
        private const string VisualMessage = "hora.combat.visual.1";

        internal static void CombatEffect(CombatVisual visual, Vector3 center, float yaw, Color color,
            int hero = -1, int damage = 0, bool shake = false)
        {
            PlayEffect(visual, center, yaw, color, hero, damage, shake);
            var session = Current;
            if (session && session.manager.IsServer && !session.changing)
                session.SendEffect(visual, center, yaw, color, hero, damage, shake);
        }

        private static void PlayEffect(CombatVisual visual, Vector3 center, float yaw, Color color,
            int hero, int damage, bool shake)
        {
            StylizedCombatVFX.Show(visual, center, yaw, color, hero);
            var local = LocalActor;
            if (!local && !InRoom && PlayerCombat.ActivePlayers.Count > 0)
                local = PlayerCombat.ActivePlayers[0];
            if (local && local.TryGetComponent<RealmPlayer>(out var player) && player.CharacterIndex == hero)
            {
                if (damage > 0) local.RegisterImpact(damage);
                if (shake) player.ShakeForImpact();
            }
        }

        private void SendEffect(CombatVisual visual, Vector3 center, float yaw, Color color,
            int hero, int damage, bool shake)
        {
            using var writer = new FastBufferWriter(48, Allocator.Temp);
            writer.WriteValueSafe(SceneManager.GetActiveScene().buildIndex);
            writer.WriteValueSafe((byte)visual);
            writer.WriteValueSafe(center);
            writer.WriteValueSafe(yaw);
            writer.WriteValueSafe((Color32)color);
            writer.WriteValueSafe((sbyte)hero);
            writer.WriteValueSafe((ushort)Mathf.Clamp(damage,0,ushort.MaxValue));
            writer.WriteValueSafe(shake);
            foreach (var entry in peers)
            {
                if (entry.Key == NetworkManager.ServerClientId || !models.TryGetValue(entry.Value.slot, out var actor)) continue;
                if ((actor.transform.position-center).sqrMagnitude > InterestRadiusSquared) continue;
                manager.CustomMessagingManager.SendNamedMessage(VisualMessage,entry.Key,writer,NetworkDelivery.ReliableSequenced);
            }
        }

        private void ReceiveEffect(ulong from, FastBufferReader reader)
        {
            if (from != NetworkManager.ServerClientId) return;
            reader.ReadValueSafe(out int scene);
            if (scene != SceneManager.GetActiveScene().buildIndex) return;
            reader.ReadValueSafe(out byte mode);
            reader.ReadValueSafe(out Vector3 center);
            reader.ReadValueSafe(out float yaw);
            reader.ReadValueSafe(out Color32 tint);
            reader.ReadValueSafe(out sbyte hero);
            reader.ReadValueSafe(out ushort damage);
            reader.ReadValueSafe(out bool shake);
            if (mode <= (byte)CombatVisual.Aura) PlayEffect((CombatVisual)mode,center,yaw,tint,hero,damage,shake);
        }
    }
}
