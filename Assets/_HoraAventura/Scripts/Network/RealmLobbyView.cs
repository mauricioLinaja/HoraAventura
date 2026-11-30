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

        private static readonly Color Ready = new Color32(66, 253, 168, 255);
        private static readonly Color Waiting = new Color32(255, 204, 104, 255);
        private static readonly Color Cyan = new Color32(50, 220, 255, 255);
        private static readonly Color Gold = new Color32(255, 196, 77, 255);
        private readonly int[] displayed = { -1, -1, -1, -1, -1 };
        private readonly GameObject[] figures = new GameObject[5];
        private MaterialPropertyBlock ringColor;
        private RealmSession session;
        private double playingAt;

        private void Start()
        {
            ringColor = new MaterialPropertyBlock();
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
            launch.onClick.AddListener(() => session.LaunchLobby());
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

            internet.gameObject.SetActive(!inRoom);
            lan.gameObject.SetActive(!inRoom);
            join.gameObject.SetActive(!inRoom);
            code.gameObject.SetActive(!inRoom);
            offline.gameObject.SetActive(!inRoom);
            back.gameObject.SetActive(inRoom && !launching);
            alias.interactable = !launching;
            ready.gameObject.SetActive(connected);
            ready.interactable = own != null && !launching;
            readyLabel.text = isReady ? "✓  LISTO" : "¡LISTO!";
            ready.image.color = isReady ? Ready : Gold;
            launch.gameObject.SetActive(session.IsHost);
            launch.interactable = session.CanLaunch;
            copy.interactable = session.RoomCode.Length > 0;
            ticket.text = session.RoomCode.Length == 0 ? "—" : session.RoomCode;
            status.text = launching ? "El portal se está abriendo…" : session.IsHost && !session.CanLaunch
                ? "El escuadrón debe estar listo" : connected ? $"{snapshot.players.Length} / 5 jugadores" : session.StatusText;

            for (int i = 0; i < heroButtons.Length; i++)
            {
                int slot = i;
                heroButtons[i].interactable = !launching && (!inRoom || connected) &&
                    !snapshot.players.Any(p => p.slot == slot && !p.own);
                heroButtons[i].image.color = i == selected ? Cyan : new Color32(48, 32, 67, 255);
            }

            for (int i = 0; i < platforms.Length; i++)
            {
                var player = i < snapshot.players.Length ? snapshot.players[i] : null;
                bool preview = i == 0 && !inRoom;
                int slot = player?.slot ?? (preview ? selected : -1);
                ShowHero(i, slot);
                plateNames[i].text = player != null ? player.alias + (player.host ? " · HOST" : "") :
                    preview ? "Tu héroe" : "Plaza libre";
                plateStates[i].text = slot < 0 ? "—" : RealmSession.HeroName(slot) +
                    (player == null ? "" : player.ready ? "\nLISTO" : "\nPREPARÁNDOSE");
                plateStates[i].color = player == null ? Cyan : player.ready ? Ready : Waiting;
                Color rim = player?.ready == true ? Ready : Cyan;
                ringColor.SetColor("_Glow", rim * (slot < 0 ? .65f : 2.2f));
                rings[i].SetPropertyBlock(ringColor);
                var point = stageCamera.WorldToScreenPoint(platforms[i].position + new Vector3(0f, 2.05f, 0f));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, point, null, out var position);
                plates[i].anchoredPosition = position;
                plates[i].gameObject.SetActive(!launching && point.z > 0f);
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
            figure.transform.localScale *= 1.65f / Mathf.Max(.1f, bounds.size.y);
        }
    }
}
