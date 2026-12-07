using UnityEngine;

namespace HoraAventura
{
    public sealed class CombatEffects : MonoBehaviour
    {
        private void Awake()
        {
            if (TryGetComponent<ParticleSystem>(out var legacy))
                legacy.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Burst(Vector3 center, Color tint, int count)
        {
            if (isActiveAndEnabled)
                StylizedCombatVFX.Show(CombatVisual.Aura, center, transform.eulerAngles.y, tint, -1);
        }
    }
}
