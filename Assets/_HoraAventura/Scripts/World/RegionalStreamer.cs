using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HoraAventura
{
    // Rendering only. Physics and navigation stay available for every remote player.
    [RequireComponent(typeof(Camera))]
    public sealed class RegionalStreamer : MonoBehaviour
    {
        [Serializable]
        private struct Sector
        {
            public string title;
            public BoxCollider area;
            public Color fog, ambient;
            public float density;
        }

        [SerializeField] private Sector[] sectors;
        [SerializeField] private LayerMask detailLayers;
        [SerializeField] private float detailDistance = 260f;
        [SerializeField] private Color neutralFog = new Color(.30f, .43f, .60f);
        [SerializeField] private Color neutralAmbient = new Color(.49f, .53f, .62f);
        private sealed class Cell
        {
            public Bounds Bounds;
            public readonly List<Renderer> Renderers = new();
            public bool Hidden;
        }

        private Camera view;
        private float originalFarClip;
        private UniversalRenderPipelineAsset worldPipeline;
        private float originalShadowDistance;
        private int originalShadowCascades;
        private const float FarClip = 390f;
        private const float DetailRange = 85f;
        private Cell[] cells;
        private float nextCull;
        private Color originalFog, originalAmbient;
        private float originalDensity;
        private bool originalEnabled;
        private FogMode originalMode;

        public string CurrentRealm { get; private set; } = "Cruce de los Cuatro Reinos";

        internal const string Crossing = "Cruce de los Cuatro Reinos";
        internal string RealmAt(Vector3 position)
        {
            foreach (var sector in sectors)
            {
                var area = sector.area;
                var p = area.transform.InverseTransformPoint(position) - area.center;
                if (Mathf.Abs(p.x) <= area.size.x * .5f && Mathf.Abs(p.z) <= area.size.z * .5f)
                    return sector.title;
            }
            return Crossing;
        }

        internal Vector4 SkyWeights(Vector3 point)
        {
            Vector4 weights = Vector4.zero;
            foreach (var sector in sectors)
            {
                int index = sector.title switch
                {
                    "Reino Dulce" => 0, "Reino Helado" => 1,
                    "Reino de Fuego" => 2, "Nocheosfera" => 3, _ => -1
                };
                if (index < 0) continue;
                var box = sector.area;
                Vector3 local = box.transform.InverseTransformPoint(point) - box.center;
                var half = box.size * .5f;
                float x = Mathf.Max(0, Mathf.Abs(local.x) - half.x);
                float z = Mathf.Max(0, Mathf.Abs(local.z) - half.z);
                var delta = box.transform.TransformVector(new Vector3(x,0,z));
                float proximity = 1f / (1f + delta.sqrMagnitude / (44f*44f));
                weights[index] = proximity*proximity;
            }
            float total = weights.x+weights.y+weights.z+weights.w;
            return total > 0 ? weights / total : new Vector4(1,0,0,0);
        }

        private void OnEnable()
        {
            view = GetComponent<Camera>();
            originalFarClip = view.farClipPlane;
            view.farClipPlane = Mathf.Min(originalFarClip, FarClip);
            var distances = new float[32];
            for (int i = 0; i < distances.Length; i++)
                if ((detailLayers.value & (1 << i)) != 0) distances[i] = Mathf.Min(detailDistance, DetailRange);
            view.layerCullDistances = distances;
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
            {
                worldPipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (worldPipeline)
                {
                    originalShadowDistance = worldPipeline.shadowDistance;
                    originalShadowCascades = worldPipeline.shadowCascadeCount;
                    worldPipeline.shadowDistance = Mathf.Min(originalShadowDistance, 28f);
                    worldPipeline.shadowCascadeCount = 1;
                }
                cells ??= FindDetails();
                nextCull = 0f;
            }

            originalFog = RenderSettings.fogColor;
            originalAmbient = RenderSettings.ambientLight;
            originalDensity = RenderSettings.fogDensity;
            originalEnabled = RenderSettings.fog;
            originalMode = RenderSettings.fogMode;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
        }

        private void LateUpdate()
        {
            var position = transform.position;
            CurrentRealm = RealmAt(position);
            // Fog and the illustrated sky cover the far field in Nocheosfera.
            float limit = CurrentRealm == "Nocheosfera" ? 175f : FarClip;
            float clip = Mathf.MoveTowards(view.farClipPlane, Mathf.Min(originalFarClip, limit),
                150f * Time.unscaledDeltaTime);
            if (clip != view.farClipPlane) view.farClipPlane = clip;
            if (cells != null && Time.unscaledTime >= nextCull)
            {
                nextCull = Time.unscaledTime + .25f;
                float regionRange = CurrentRealm == "Nocheosfera" ? 39f : DetailRange;
                float visibleDistance = Mathf.Min(detailDistance, regionRange);
                foreach (var cell in cells)
                {
                    float radius = visibleDistance + (cell.Hidden ? 0f : 8f);
                    bool hide = cell.Bounds.SqrDistance(position) > radius * radius;
                    if (hide == cell.Hidden) continue;
                    cell.Hidden = hide;
                    foreach (var renderer in cell.Renderers)
                        if (renderer) renderer.enabled = !hide;
                }
            }
            var fog = neutralFog;
            var ambient = neutralAmbient;
            float density = .0018f;
            float closest = 35f;
            foreach (var sector in sectors)
            {
                float distance = Vector3.Distance(position, sector.area.ClosestPoint(position));
                if (distance >= closest) continue;
                closest = distance;
                float weight = 1f - distance / 35f;
                fog = Color.Lerp(neutralFog, sector.fog, weight);
                ambient = Color.Lerp(neutralAmbient, sector.ambient, weight);
                density = Mathf.Lerp(.0018f, sector.density, weight);
            }
            float t = 1f - Mathf.Exp(-2.5f * Time.unscaledDeltaTime);
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, fog, t);
            RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, ambient, t);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, density, t);
        }

        private Cell[] FindDetails()
        {
            var groups = new Dictionary<Vector2Int, Cell>();
            foreach (var sector in sectors)
            {
                var geometry = sector.area.transform.parent.GetComponentInChildren<NavMeshSurface>();
                foreach (var renderer in geometry.GetComponentsInChildren<MeshRenderer>())
                {
                    var bounds = renderer.bounds;
                    var size = bounds.size;
                    if (!renderer.enabled) continue;
                    bool batch = renderer.transform.parent && renderer.transform.parent.name == "Lotes opacos";
                    bool detail = (detailLayers.value & (1 << renderer.gameObject.layer)) != 0;
                    if (!batch && !detail && Mathf.Max(size.x,size.y,size.z) >= 32f) continue;
                    var key = new Vector2Int(Mathf.FloorToInt(bounds.center.x / 24f), Mathf.FloorToInt(bounds.center.z / 24f));
                    if (!groups.TryGetValue(key, out var cell))
                    {
                        cell = new Cell { Bounds = bounds };
                        groups.Add(key, cell);
                    }
                    cell.Bounds.Encapsulate(bounds);
                    cell.Renderers.Add(renderer);
                }
            }
            var result = new Cell[groups.Count];
            groups.Values.CopyTo(result, 0);
            return result;
        }

        private void OnDisable()
        {
            if (worldPipeline)
            {
                worldPipeline.shadowDistance = originalShadowDistance;
                worldPipeline.shadowCascadeCount = originalShadowCascades;
                worldPipeline = null;
            }
            if (!gameObject.scene.isLoaded) return;
            if (cells != null)
                foreach (var cell in cells)
                {
                    if (!cell.Hidden) continue;
                    cell.Hidden = false;
                    foreach (var renderer in cell.Renderers)
                        if (renderer) renderer.enabled = true;
                }
            if (view) view.farClipPlane = originalFarClip;
            RenderSettings.fogColor = originalFog;
            RenderSettings.ambientLight = originalAmbient;
            RenderSettings.fogDensity = originalDensity;
            RenderSettings.fog = originalEnabled;
            RenderSettings.fogMode = originalMode;
        }
    }
}
