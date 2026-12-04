using System;
using UnityEngine;

namespace HoraAventura
{
    [Flags]
    internal enum PlayerButtons : ushort
    {
        None = 0, Sprint = 1, Jump = 2, Dodge = 4, Reset = 8, Basic = 16, Special = 32,
        Ability = 64, Ultimate = 128, Interact = 256, Celebrate = 512, Heal = 1024
    }

    [Serializable]
    internal struct RealmInput
    {
        public Vector2 Move;
        public float Yaw;
        public PlayerButtons Buttons;
        public bool Pressed(PlayerButtons button) => (Buttons & button) != 0;
    }

    [Serializable]
    internal struct MotionFrame
    {
        public Vector3 position;
        public float yaw;
        public int pose;
        public float normalized;
        public float pitch;
    }

    [Serializable]
    internal struct PlayerFrame
    {
        public int slot;
        public int health, maxHealth, charges;
        public float energy;
        public MotionFrame motion;
        public string action;
        public bool downed;
        public float basic, special, ability, ultimate;
    }

    [Serializable]
    internal struct NpcFrame
    {
        public string id;
        public int state, health, maximum;
        public byte phase;
        public Vector3 warning;
        public MotionFrame motion;
        public bool windup, secondForm, riftActive;
    }

    [Serializable]
    internal sealed class RealmFrame
    {
        public int realm;
        public int ownSlot;
        public uint sequence;
        public PlayerFrame[] players;
        public int playerCount;
        public NpcFrame[] npcs;
    }

    internal struct FinalBattleFrame
    {
        public byte stage;
        public double changedAt;
        public uint roster;
        public bool initialized;
    }

    [Serializable]
    internal sealed class DialogueFrame
    {
        public string speaker;
        public string line;
        public string prompt;
    }

    internal static class RealmAnimation
    {
        public static void Capture(Animator animator, ref MotionFrame frame)
        {
            var state = animator.IsInTransition(0)
                ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);
            frame.pose = state.fullPathHash;
            frame.normalized = state.normalizedTime;
        }

        public static void Apply(Animator animator, MotionFrame frame, ref int currentPose)
        {
            if (frame.pose == 0 || currentPose == frame.pose || !animator.HasState(0, frame.pose)) return;
            currentPose = frame.pose;
            animator.CrossFade(frame.pose, .08f, 0, Mathf.Clamp01(frame.normalized % 1f));
        }
    }
}
