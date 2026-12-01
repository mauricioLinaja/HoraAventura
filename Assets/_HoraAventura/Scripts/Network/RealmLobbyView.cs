using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace HoraAventura
{
    public sealed class RealmLobbyView : MonoBehaviour
    {
        [SerializeField] private Camera stageCamera;
        [SerializeField] private PlayableDirector cinematic;
        [SerializeField] private GameObject departure;
        [SerializeField] private Transform[] platforms;
        [SerializeField] private Renderer[] rings;
        [SerializeField] private GameObject[] heroes;
        [SerializeField] private RuntimeAnimatorController[] animators;
        [SerializeField] private RectTransform[] plates;
        [SerializeField] private TextMeshProUGUI[] plateNames, plateStates;
        [SerializeField] private Button[] heroButtons;
        [SerializeField] private Button internet, lan, join, copy, offline, back, ready, launch;
        [SerializeField] private TMP_InputField alias, code;
        [SerializeField] private TextMeshProUGUI ticket, status, readyLabel;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private GameObject connectionBar;
        [SerializeField] private Image connectionIndicator;
        [SerializeField] private TextMeshProUGUI squadTitle;
        [SerializeField] private Sprite[] portraits;
        [SerializeField] private Sprite emptyPortrait;
        [SerializeField] private Image[] squadPortraits, heroBadges;
        [SerializeField] private TextMeshProUGUI[] squadNames, squadStates;
        [SerializeField] private GameObject[] squadCrowns, squadSignals, plateCrowns, plateEmptyIcons;
        [SerializeField] private Image readyIcon;
        [SerializeField] private RectTransform interfaceFrame;
        [SerializeField] private Renderer[] vortices;

        private static readonly Color Ready = new Color32(56, 242, 156, 255);
        private static readonly Color Waiting = new Color32(255, 204, 104, 255);
        private static readonly Color Cyan = new Color32(41, 227, 255, 255);
        private static readonly Color Gold = new Color32(245, 185, 66, 255);
        private readonly int[] displayed = { -1, -1, -1, -1, -1 };
        private readonly GameObject[] figures = new GameObject[5];
        private MaterialPropertyBlock ringColor, vortexOffset;
        private RealmSession session;
        private double playingAt;

        private void Start()
        {
            ringColor = new MaterialPropertyBlock();
            vortexOffset = new MaterialPropertyBlock();
            session = RealmSession.Current;
            alias.onEndEdit.AddListener(session.SetLobbyAlias);
            for (int i = 0; i < heroButtons.Length; i++)
            {
                int slot = i;
                heroButtons[i].onClick.AddListener(() => session.ChooseHero(slot));
            }
            internet.onClick.AddListener(() => { ApplyAlias(); _ = session.OpenInternet(); });
            lan.onClick.AddListener(() => { ApplyAlias(); session.OpenLocalRoom(); });
            join.onClick.AddListener(Join);
            offline.onClick.AddListener(RealmSession.PlayOffline);
            back.onClick.AddListener(() => _ = session.Leave());
            copy.onClick.AddListener(() => GUIUtility.systemCopyBuffer = session.RoomCode);
            ready.onClick.AddListener(() =>
            {
                var own = session.LobbyView.players.FirstOrDefault(player => player.own);
                if (own != null) session.SetReady(!own.ready);
            });
            launch.onClick.AddListener(() =>
            {
                if (!RealmSession.InRoom) RealmSession.PlayOffline();
                else if (session.IsHost) session.LaunchLobby();
            });
        }

        private void ApplyAlias() => session.SetLobbyAlias(alias.text);

        private void Join()
        {
            ApplyAlias();
            string value = code.text.Trim();
            if (value.StartsWith("L-", System.StringComparison.Ordinal)) session.JoinLocalRoom(value);
            else _ = session.JoinInternet(value);
        }

        private void LateUpdate()
        {
            if (!session) return;
            var snapshot = session.LobbyView;
            bool connected = session.IsConnectedToRoom;
            bool inRoom = RealmSession.InRoom;
            bool launching = snapshot.launchTime > 0;
            var own = snapshot.players.FirstOrDefault(p => p.own);
            bool isReady = own != null && own.ready;
            int selected = own?.slot ?? session.PreferredHero;

            connectionBar.SetActive(!inRoom);
            back.gameObject.SetActive(inRoom && !launching);
            alias.interactable = !launching;
            ready.gameObject.SetActive(connected);
            ready.interactable = own != null && !launching;
            readyLabel.text = isReady ? "LISTO" : "¡LISTO!";
            readyIcon.enabled = isReady;
            ready.image.color = isReady ? Ready : Gold;
            launch.gameObject.SetActive(!inRoom || session.IsHost);
            launch.interactable = !inRoom || session.CanLaunch;
            copy.interactable = session.RoomCode.Length > 0;
            ticket.text = session.RoomCode.Length == 0 ? "—" : session.RoomCode;
            status.text = launching ? "Iniciando viaje" : connected ? "Sala abierta" :
                inRoom ? "Conectando..." : string.IsNullOrWhiteSpace(session.StatusText) ? "Sin conexión" : session.StatusText;
            connectionIndicator.color = connected ? Ready : Waiting;
            squadTitle.SetText("ESCUADRA ({0}/{1})", snapshot.players.Length, RealmSession.Capacity);
            interfaceFrame.gameObject.SetActive(!launching);

            for (int i = 0; i < heroButtons.Length; i++)
            {
                bool occupiedByOther = false;
                foreach (var player in snapshot.players)
                {
                    if (player.slot != i || player.own) continue;
                    occupiedByOther = true;
                    break;
                }
                heroButtons[i].interactable = !launching && (!inRoom || connected) && !occupiedByOther;
                bool current = i == selected;
                heroButtons[i].image.color = current ? new Color32(18, 91, 122, 255) : Color.white;
                heroBadges[i].gameObject.SetActive(current);
            }

            for (int i = 0; i < platforms.Length; i++)
            {
                var player = i < snapshot.players.Length ? snapshot.players[i] : null;
                bool preview = i == 0 && !inRoom;
                int slot = player?.slot ?? (preview ? selected : -1);
                ShowHero(i, slot);
                bool occupied = slot >= 0;
                plateNames[i].text = player != null ? player.alias : preview ? "Tu héroe" : "Plaza libre";
                plateNames[i].rectTransform.anchoredPosition = new Vector2(0, occupied ? 9 : 0);
                plateStates[i].text = occupied ? RealmSession.HeroName(slot) : "";
                plateStates[i].color = player?.ready == true ? Ready : Cyan;
                plateCrowns[i].SetActive(player?.host == true);
                plateEmptyIcons[i].SetActive(!occupied);
                squadPortraits[i].sprite = player != null ? portraits[player.slot] : emptyPortrait;
                squadNames[i].text = player != null ? player.alias : "Plaza libre";
                squadStates[i].text = player == null ? "" : player.host
                    ? (player.ready ? "Anfitrión  /  LISTO" : "Anfitrión  /  Preparándose")
                    : player.ready ? "LISTO" : "Preparándose";
                squadStates[i].color = player?.ready == true ? Ready : Waiting;
                squadCrowns[i].SetActive(player?.host == true);
                squadSignals[i].SetActive(player != null);
                Color rim = player?.ready == true ? Ready : Cyan;
                ringColor.SetColor("_Glow", rim * (slot < 0 ? .65f : 2.2f));
                rings[i].SetPropertyBlock(ringColor);
                var point = stageCamera.WorldToScreenPoint(platforms[i].position + Vector3.up * (occupied ? (i == 0 ? 1.91f : 1.63f) : 1.05f));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, point, null, out var position);
                plates[i].anchoredPosition = position;
                plates[i].gameObject.SetActive(!launching && point.z > 0f);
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
