using UnityEngine;

namespace HoraAventura
{
    public sealed class CombatHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maximum = 100;
        public int Maximum => maximum;
        public int Current { get; private set; }
        public bool Depleted => Current == 0;

        private void Awake() => Restore();
        internal void SetMaximum(int value, bool restore)
        {
            maximum = Mathf.Max(1, value);
            Current = restore ? maximum : Mathf.Min(Current, maximum);
        }

        internal void Recover(int amount)
        {
            if (RealmSession.HasAuthority && !Depleted)
                Current = Mathf.Min(maximum, Current + amount);
        }

        public void Restore() => Current = maximum;
        internal void ApplyReplica(int current) => Current = Mathf.Clamp(current, 0, maximum);

        public bool Damage(int amount)
        {
            if (!RealmSession.HasAuthority || amount <= 0 || Depleted) return false;
            Current = Mathf.Max(0, Current - amount);
            return true;
        }
    }
}
