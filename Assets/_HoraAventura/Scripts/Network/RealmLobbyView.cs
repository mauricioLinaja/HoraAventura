using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace HoraAventura
{
    public sealed partial class RealmLobbyView : MonoBehaviour
    {
        [SerializeField] private Camera stageCamera;
        [SerializeField] private PlayableDirector cinematic;
        [SerializeField] private GameObject departure;
        [SerializeField] private Transform[] platforms;
        [SerializeField] private Renderer[] rings;
        [SerializeField] private GameObject[] heroes;
        [SerializeField] private RuntimeAnimatorController[] animators;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private Renderer[] vortices;
        [SerializeField] private HUDTheme theme;
        [SerializeField] private CombatProfile[] profiles;

        private readonly int[] displayed = { -1, -1, -1, -1, -1 };
        private readonly GameObject[] figures = new GameObject[5];
        private MaterialPropertyBlock ringColor, vortexOffset;
        private RealmSession session;
        private double playingAt;

        private void Start()
        {
            session = RealmSession.Current;
            ringColor = new MaterialPropertyBlock();
            vortexOffset = new MaterialPropertyBlock();
            BuildInterface();
        }

        private void LateUpdate()
        {
            if (!session) return;
            var snapshot = session.LobbyView;
            bool inRoom = RealmSession.InRoom;
            bool launching = snapshot.launchTime > 0;
            int selected = snapshot.players.FirstOrDefault(p => p.own)?.slot ?? session.PreferredHero;
            RefreshInterface(snapshot, selected, inRoom, launching);

            for (int i = 0; i < platforms.Length; i++)
            {
                var player = i < snapshot.players.Length ? snapshot.players[i] : null;
                int slot = player?.slot ?? (i == 0 && !inRoom ? selected : -1);
                ShowHero(i, slot);
                Color rim = player?.ready == true ? theme.green : theme.cyan;
                ringColor.SetColor("_Glow", rim * (slot < 0 ? .65f : 2.2f));
                rings[i].SetPropertyBlock(ringColor);
                if (player == null || !squad.gameObject.activeSelf) continue;
                var point = stageCamera.WorldToScreenPoint(platforms[i].position + Vector3.up * (i == 0 ? 1.91f : 1.63f));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, point, null, out var position);
                plateRoots[i].anchoredPosition = position;
                plateRoots[i].gameObject.SetActive(point.z > 0f);
            }

            if (vortices != null)
            {
                float phase = Time.unscaledTime * .53f;
                for (int i = 0; i < vortices.Length; i++)
                {
                    float angle = phase + i * 1.7f;
                    vortexOffset.SetVector("_BaseMap_ST", new Vector4(.95f, .95f,
                        .025f + .018f * Mathf.Cos(angle), .025f + .018f * Mathf.Sin(angle)));
                    vortices[i].SetPropertyBlock(vortexOffset);
                }
            }
            if (launching && session.LobbyClock >= snapshot.launchTime && playingAt != snapshot.launchTime)
            {
                playingAt = snapshot.launchTime;
                departure.SetActive(true);
                cinematic.time = session.LobbyClock - playingAt;
                cinematic.Play();
            }
            else if (!launching && playingAt > 0)
            {
                playingAt = 0;
                cinematic.Stop();
                departure.SetActive(false);
            }
        }

        private void ShowHero(int index, int slot)
        {
            if (displayed[index] == slot) return;
            displayed[index] = slot;
            if (figures[index]) Destroy(figures[index]);
            if (slot < 0) return;
            var figure = Instantiate(heroes[slot], platforms[index], false);
            figures[index] = figure;
            var animator = figure.GetComponentInChildren<Animator>();
            animator.runtimeAnimatorController = animators[slot];
            animator.applyRootMotion = false;
            animator.Play("Base Layer.Idle");
            // Presentation scale keeps the small and tall heroes readable under the same camera.
            var renderers = figure.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
            float presentationHeight = index == 0 ? 1.79f : 1.51f;
            float scale = presentationHeight / Mathf.Max(.1f, bounds.size.y);
            figure.transform.localScale *= scale;
            var offset = bounds.center - platforms[index].position;
            figure.transform.position -= new Vector3(offset.x, bounds.min.y - platforms[index].position.y, offset.z) * scale;
        }
    }
}
