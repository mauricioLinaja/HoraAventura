using System;
using UnityEngine;

namespace HoraAventura
{
    public enum CombatCommand { Basic, Special, Ability, Ultimate }

    public sealed class CombatProfile : ScriptableObject
    {
        [Serializable]
        public struct Strike
        {
            public string label;
            public string state;
            public float duration;
            public float impactAt;
            public float range;
            public float halfAngle;
            public int damage;
            public float cooldown;
        }

        public Strike basic;
        public Strike combo;
        public Strike special;
        public Strike ability;
        public Strike ultimate;
        public Color tint;
    }
}
