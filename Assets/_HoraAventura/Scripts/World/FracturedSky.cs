using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace HoraAventura
{
    public sealed class FracturedSky : MonoBehaviour
    {
        private static readonly int Weights = Shader.PropertyToID("_Weights");
        private static readonly int Horizon = Shader.PropertyToID("_Horizon");
        private static readonly Color[] Mist =
        {
            new(.68f,.48f,.50f), new(.40f,.65f,.76f), new(.48f,.20f,.12f), new(.19f,.11f,.34f)
        };

        private Material sky, previousSky;
        private VolumeProfile volumeProfile;
        private Camera view;
        private RegionalStreamer streamer;
        private RegionalWeather weather;
        private CameraClearFlags oldClearFlags;
        private Vector4 weights;
        private int fixedRealm;
        private bool interior, connected, changedBackground;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        private static void Install(Scene scene, LoadSceneMode mode)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            int realm = scene.name switch
            {
                "MundoOoo" or "ReinoDulce" => 0,
                "ReinoHelado" => 1,
                "ReinoFuego" => 2,
                "Nocheosfera" or "SalaMultijugador" or "SantuarioFractura" => 3,
                _ => -1
            };
            if (realm < 0) return;
            var template = Resources.Load<Material>("FracturedRealms/Sky");
            if (!template) return;
            var root = new GameObject("Cielo y clima regional");
            SceneManager.MoveGameObjectToScene(root, scene);
            var runtime = root.AddComponent<FracturedSky>();
            runtime.Initialize(scene.name, realm, template);
        }

        private void Initialize(string scene, int realm, Material template)
        {
            fixedRealm = realm;
            weights[realm] = 1;
            interior = scene == "SalaMultijugador" || scene == "SantuarioFractura";
            connected = scene == "MundoOoo";
            previousSky = RenderSettings.skybox;
            sky = new Material(template);
            RenderSettings.skybox = sky;
            var particleMaterial = Resources.Load<Material>("FracturedRealms/Weather");
            if (particleMaterial) weather = new RegionalWeather(transform, particleMaterial);
            if (scene != "SalaMultijugador")
            {
                var profileVolume = gameObject.AddComponent<Volume>();
                profileVolume.isGlobal = true;
                profileVolume.priority = 50;
                volumeProfile = ScriptableObject.CreateInstance<VolumeProfile>();
                var bloom = volumeProfile.Add<Bloom>();
                bloom.threshold.Override(1.05f);
                bloom.intensity.Override(.55f);
                bloom.scatter.Override(.65f);
                bloom.maxIterations.Override(4);
                bloom.downscale.Override(BloomDownscaleMode.Quarter);
                profileVolume.sharedProfile = volumeProfile;
                var effect = Resources.Load<Material>("FracturedRealms/Slash");
                if (effect) gameObject.AddComponent<StylizedCombatVFX>().Prepare(effect);
            }
            ApplySky();
        }

        private void LateUpdate()
        {
            if (!view)
            {
                view = Camera.main;
                if (!view && !connected && interior) view = FindAnyObjectByType<Camera>();
                if (!view) return;
                oldClearFlags = view.clearFlags;
                view.clearFlags = CameraClearFlags.Skybox;
                changedBackground = true;
                if (!view.TryGetComponent(out streamer) && connected)
                    streamer = FindAnyObjectByType<RegionalStreamer>();
                if (volumeProfile)
                {
                    view.allowHDR = true;
                    view.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                }
            }
            Vector4 target = Vector4.zero;
            target[fixedRealm] = 1;
            if (streamer) target = streamer.SkyWeights(view.transform.position);
            weights = Vector4.Lerp(weights, target, 1 - Mathf.Exp(-2.5f * Time.unscaledDeltaTime));
            ApplySky();
            weather?.Tick(view.transform.position, weights, interior);
        }

        private void ApplySky()
        {
            Color mist = streamer ? RenderSettings.fogColor :
                Mist[0]*weights.x + Mist[1]*weights.y + Mist[2]*weights.z + Mist[3]*weights.w;
            sky.SetVector(Weights, weights);
            sky.SetColor(Horizon, mist);
        }

        private void OnDestroy()
        {
            if (view && changedBackground) view.clearFlags = oldClearFlags;
            if (sky && RenderSettings.skybox == sky) RenderSettings.skybox = previousSky;
            if (sky) Destroy(sky);
            if (volumeProfile)
            {
                foreach (var component in volumeProfile.components) Destroy(component);
                Destroy(volumeProfile);
            }
        }
    }
}
