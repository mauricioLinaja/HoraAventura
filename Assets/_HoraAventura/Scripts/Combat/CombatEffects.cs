using UnityEngine;

namespace HoraAventura
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class CombatEffects : MonoBehaviour
    {
        private ParticleSystem particles;

        private void Awake() => particles = GetComponent<ParticleSystem>();

        public void Burst(Vector3 center, Color tint, int count)
        {
            if (!isActiveAndEnabled) return;
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                var direction = new Vector3(Mathf.Cos(angle), .38f + .15f * (i % 3), Mathf.Sin(angle));
                var spark = new ParticleSystem.EmitParams
                {
                    position = center + direction * .13f,
                    velocity = direction * (1.4f + .4f * (i % 4)),
                    startColor = tint,
                    startLifetime = .24f + .04f * (i % 4),
                    startSize = .075f + .028f * (i % 3)
                };
                particles.Emit(spark, 1);
            }
        }
    }
}
