using Unity.Profiling;
using UnityEngine;

namespace HoraAventura
{
    internal sealed class RegionalWeather
    {
        private struct Emitter
        {
            internal ParticleSystem System;
            internal int Realm;
            internal float Rate;
        }

        private static readonly ProfilerMarker UpdateMarker = new("Ooo.RegionalWeather");
        private readonly GameObject root;
        private readonly Emitter[] emitters;
        private Vector3 lastPosition;
        private bool anchored;
        private float refreshAt;

        internal RegionalWeather(Transform owner, Material material)
        {
            root = new GameObject("Regional weather");
            root.transform.SetParent(owner, false);
            emitters = new[]
            {
                Make("Brisa dulce", 0, 24, new Color(1,.73f,.39f), new Color(1,.43f,.68f), new Vector3(.55f,.19f,.07f), 4, .09f, false),
                Make("Lluvia cristalina", 0, 210, new Color(.63f,.87f,1), Color.white, new Vector3(3,-14,.7f), 1.25f, .05f, true),
                Make("Nieve", 1, 160, new Color(.57f,.84f,1), Color.white, new Vector3(.65f,-1.85f,.12f), 4.7f, .12f, false),
                Make("Lluvia de magma", 2, 125, new Color(1,.31f,.08f), new Color(1,.8f,.24f), new Vector3(5,-10,2), 1.5f, .095f, true),
                Make("Brasas", 2, 43, new Color(1,.34f,.08f), new Color(1,.8f,.29f), new Vector3(.7f,.9f,.25f), 3.8f, .08f, false),
                Make("Lluvia espectral", 3, 135, new Color(.66f,.35f,1), new Color(.34f,.88f,1), new Vector3(2,-9,1.5f), 1.7f, .063f, true),
                Make("Fuegos fatuos", 3, 38, new Color(.24f,.5f,1), new Color(.51f,.78f,1), new Vector3(.4f,.43f,.32f), 4.3f, .17f, false),
                Make("Motas astrales", 4, 25, new Color(.47f,.6f,1), new Color(.8f,.49f,1), new Vector3(.24f,.16f,.08f), 4, .1f, false)
            };

            Emitter Make(string name, int realm, float rate, Color a, Color b, Vector3 velocity, float life, float size, bool streak)
            {
                var obj = new GameObject(name);
                obj.transform.SetParent(root.transform, false);
                obj.transform.localPosition = streak ? Vector3.up * 5 : Vector3.zero;
                var particles = obj.AddComponent<ParticleSystem>();
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = particles.main;
                main.loop = true;
                main.playOnAwake = false;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.startSpeed = 0;
                main.startColor = new ParticleSystem.MinMaxGradient(a,b);
                main.startSize = new ParticleSystem.MinMaxCurve(size*.5f,size);
                main.startLifetime = new ParticleSystem.MinMaxCurve(life*.72f,life);
                main.maxParticles = Mathf.CeilToInt(rate*life)+4;
                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(30,18,30);
                var drift = particles.velocityOverLifetime;
                drift.enabled = true;
                drift.space = ParticleSystemSimulationSpace.World;
                drift.x = velocity.x;
                drift.y = velocity.y;
                drift.z = velocity.z;
                if (realm == 1 || (!streak && realm == 3))
                {
                    var noise = particles.noise;
                    noise.enabled = true;
                    noise.strength = .38f;
                    noise.frequency = .38f;
                    noise.scrollSpeed = .22f;
                    noise.quality = ParticleSystemNoiseQuality.Low;
                    noise.octaveCount = 1;
                }
                var fade = particles.colorOverLifetime;
                fade.enabled = true;
                var gradient = new Gradient();
                gradient.SetKeys(new[] { new GradientColorKey(Color.white,0), new GradientColorKey(Color.white,1) },
                    new[] { new GradientAlphaKey(0,0), new GradientAlphaKey(.85f,.17f), new GradientAlphaKey(.85f,.72f), new GradientAlphaKey(0,1) });
                fade.color = gradient;
                var emission = particles.emission;
                emission.rateOverTime = 0;
                var renderer = particles.GetComponent<ParticleSystemRenderer>();
                renderer.sharedMaterial = material;
                renderer.renderMode = streak ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
                renderer.lengthScale = streak ? 3.6f : 1;
                renderer.velocityScale = streak ? .18f : 0;
                return new Emitter { System = particles, Realm = realm, Rate = rate };
            }
        }

        internal void Tick(Vector3 position, Vector4 weights, bool indoors)
        {
            using (UpdateMarker.Auto())
            {
                root.transform.position = position;
                bool reset = !anchored || (position-lastPosition).sqrMagnitude > 35*35;
                anchored = true;
                lastPosition = position;
                if (!reset && Time.unscaledTime < refreshAt) return;
                refreshAt = Time.unscaledTime + .16f;
                float storm = Mathf.SmoothStep(0,1,Mathf.Clamp01(.5f + .67f * Mathf.Sin(Time.time * .105f + 1.15f)));
                for (int i = 0; i < emitters.Length; i++)
                {
                    var e = emitters[i];
                    float weight = indoors ? (e.Realm == 4 ? 1 : 0) : (e.Realm < 4 ? weights[e.Realm] : 0);
                    if (i == 0) weight *= 1 - storm;
                    if (i == 1) weight *= storm;
                    if (reset) e.System.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                    var rate = e.System.emission;
                    rate.rateOverTime = e.Rate * weight;
                    if (weight > .015f && !e.System.isPlaying) e.System.Play(false);
                    else if (weight <= .015f && e.System.isPlaying) e.System.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                }
            }
        }
    }
}
