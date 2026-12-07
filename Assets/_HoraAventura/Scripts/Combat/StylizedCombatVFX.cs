using UnityEngine;
using UnityEngine.Rendering;

namespace HoraAventura
{
    internal enum CombatVisual : byte { Basic, Combo, Special, Ability, Ultimate, Hit, HeavyHit, Aura }

    internal sealed class StylizedCombatVFX : MonoBehaviour
    {
        private sealed class Slot
        {
            internal Transform Transform;
            internal MeshFilter Mesh;
            internal MeshRenderer Renderer;
            internal MaterialPropertyBlock Properties;
            internal float Started, Duration;
            internal bool Billboard;
            internal float Roll;
        }

        private const int PoolSize = 48;
        private static readonly int Tint = Shader.PropertyToID("_Tint");
        private static readonly int Age = Shader.PropertyToID("_Age");
        private static readonly int Shape = Shader.PropertyToID("_Shape");
        private readonly Slot[] slots = new Slot[PoolSize];
        private static StylizedCombatVFX current;
        private Mesh crescent, circle, quad;
        private int cursor;
        private Camera view;
        private static readonly Color[] Hues = { new(.08f,.78f,1), new(1,.58f,.12f), new(.06f,1,.85f), new(1,.29f,.65f), new(.42f,.74f,1) };
        private static readonly Color[] Accents = { new(.86f,.13f,1), new(1,.76f,.32f), new(1,.11f,.69f), new(.65f,.42f,1), new(.74f,.94f,1) };

        internal static Color HeroTint(int hero, CombatVisual action) =>
            hero == 0 && action == CombatVisual.Ultimate ? new Color(1,.72f,.12f) : Hues[hero];

        internal void Prepare(Material material)
        {
            current = this;
            crescent = SlashArcMesh.Create(222f);
            circle = SlashArcMesh.Create(356f);
            quad = new Mesh { name = "Combat flash", vertices = new[] {
                new Vector3(-.5f,-.5f), new Vector3(.5f,-.5f), new Vector3(-.5f,.5f), new Vector3(.5f,.5f) },
                uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one },
                triangles = new[] { 0,2,1,1,2,3 } };
            for (int i = 0; i < slots.Length; i++)
            {
                var obj = new GameObject("Efecto de combate", typeof(MeshFilter), typeof(MeshRenderer));
                obj.transform.SetParent(transform, false);
                var renderer = obj.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                renderer.enabled = false;
                slots[i] = new Slot { Transform = obj.transform, Mesh = obj.GetComponent<MeshFilter>(), Renderer = renderer,
                    Properties = new MaterialPropertyBlock() };
            }
        }

        internal static void Show(CombatVisual action, Vector3 point, float yaw, Color tint, int hero)
        {
            if (current) current.Play(action, point, yaw, tint, hero);
        }

        private void Play(CombatVisual action, Vector3 point, float yaw, Color tint, int hero)
        {
            if (!view) view = Camera.main;
            if (view && (view.transform.position - point).sqrMagnitude > 85*85) return;
            var heading = Quaternion.Euler(0,yaw,0);
            if (action >= CombatVisual.Hit)
            {
                bool heavy = action == CombatVisual.HeavyHit;
                Emit(quad, point, heading, Vector3.one*(heavy?2.85f:1.45f), tint, 2, heavy?.20f:.13f, true, 11);
                if (heavy) Emit(quad, point, heading, new Vector3(5.7f,.62f,1), new Color(BeamTint(tint.r),tint.g*.36f,BeamTint(tint.b)), 1, .19f, true, 22);
                return;
            }
            float tilt = action == CombatVisual.Combo ? 35 : -32;
            float scale = action == CombatVisual.Ultimate ? 4.7f : action == CombatVisual.Ability ? 3.4f : 2.35f;
            bool spin = action == CombatVisual.Special || action == CombatVisual.Ultimate;
            var rotation = heading * Quaternion.Euler(action == CombatVisual.Special ? 0 : 12, 0, tilt);
            Emit(spin ? circle : crescent, point, rotation, Vector3.one*scale, tint, 0, action == CombatVisual.Basic ? .16f : .225f);
            if (action != CombatVisual.Basic)
            {
                var secondary = hero >= 0 && hero < Accents.Length ? Accents[hero] : tint;
                Emit(spin ? circle : crescent, point + Vector3.up*.15f,
                    heading * Quaternion.Euler(-21,26,-tilt), Vector3.one*(scale*.89f), secondary, 0, .235f);
            }
        }

        private static float BeamTint(float value) => Mathf.Max(.64f,value);

        private void Emit(Mesh mesh, Vector3 point, Quaternion rotation, Vector3 scale, Color tint,
            int shape, float duration, bool billboard = false, float roll = 0)
        {
            var slot = slots[cursor];
            cursor = (cursor + 1) % slots.Length;
            slot.Mesh.sharedMesh = mesh;
            slot.Started = Time.unscaledTime;
            slot.Duration = duration;
            slot.Billboard = billboard;
            slot.Roll = roll;
            slot.Transform.SetPositionAndRotation(point, billboard && view
                ? view.transform.rotation * Quaternion.Euler(0,0,roll) : rotation);
            slot.Transform.localScale = scale;
            slot.Properties.SetColor(Tint,tint);
            slot.Properties.SetFloat(Shape,shape);
            slot.Properties.SetFloat(Age,0);
            slot.Renderer.SetPropertyBlock(slot.Properties);
            slot.Renderer.enabled = true;
        }

        private void LateUpdate()
        {
            foreach (var slot in slots)
            {
                if (!slot.Renderer.enabled) continue;
                float age = (Time.unscaledTime-slot.Started)/slot.Duration;
                if (age >= 1) { slot.Renderer.enabled = false; continue; }
                if (slot.Billboard && view) slot.Transform.rotation = view.transform.rotation * Quaternion.Euler(0,0,slot.Roll);
                slot.Properties.SetFloat(Age,age);
                slot.Renderer.SetPropertyBlock(slot.Properties);
            }
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
            Destroy(crescent);
            Destroy(circle);
            Destroy(quad);
        }
    }
}
