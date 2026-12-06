using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static HoraAventura.HudUI;

namespace HoraAventura
{
    public sealed partial class RealmLobbyView
    {
        private static readonly Color Navy = new Color32(16, 26, 51, 246);
        private static readonly Color Blue = new Color32(22, 36, 71, 255);
        private static readonly Color Gold = new Color32(232, 194, 102, 255);
        private static readonly Color Cream = new Color32(255, 240, 184, 255);
        private static readonly Color Amber = new Color32(255, 204, 104, 255);
        private static readonly string[] Roles = { "Espadachín", "Luchador elástico", "Atacante digital", "Control de área", "Mago de hielo" };
        private static readonly string[] Worlds = { "Reino Dulce", "Reino Helado", "Reino de Fuego", "Nocheosfera" };
        private static readonly string[] WorldNotes = {
            "Barrios de caramelo y caminos custodiados por los Guardias Banana.",
            "Aldeas de iglús y pasos montañosos entre cuevas y acantilados.",
            "Fraguas, cráteres y llanuras volcánicas habitadas por Flambos.",
            "Refugios y ruinas donde patrullan las fuerzas de la Fractura."
        };

        private HudUI ui;
        private RectTransform title, squad, modal, createPane, joinPane, guidePane;
        private TMP_InputField alias, code;
        private TextMeshProUGUI progress, soloLabel, notice, roomCode, squadCount, copyLabel, readyLabel, heroName, heroStats;
        private Button solo, connect, openLan, openRelay, copy, ready, launch, back;
        private Image selectedFace;
        private CanvasGroup titleGroup, squadGroup;
        private readonly Button[] heroButtons = new Button[5];
        private readonly TextMeshProUGUI[] heroLevels = new TextMeshProUGUI[5], heroStates = new TextMeshProUGUI[5];
        private readonly TextMeshProUGUI[] members = new TextMeshProUGUI[5], memberStates = new TextMeshProUGUI[5],
            plateNames = new TextMeshProUGUI[5], skills = new TextMeshProUGUI[4];
        private readonly Image[] memberPortraits = new Image[5], memberCrowns = new Image[5];
        private readonly RectTransform[] plateRoots = new RectTransform[5];
        private InputActionAsset controls;
        private readonly HudBindings bindings = new();
        private readonly TextMeshProUGUI[] guideKeys = new TextMeshProUGUI[6];
        private bool preview, leaving, wasOnStage;
        private string feedback;
        private float copiedUntil, nextSummary;
        private int lastHero = -1;
        private int pendingHero = -1;
        private QuestCampaign lastCampaign;
        private GameObject previousFocus;

        private void BuildInterface()
        {
            ui = new HudUI(theme);
            controls = Resources.Load<InputActionAsset>("RealmControls");
            title = Layer("TitleScreen");
            titleGroup = title.gameObject.AddComponent<CanvasGroup>();
            squad = Layer("SquadStage");
            squadGroup = squad.gameObject.AddComponent<CanvasGroup>();
            BuildTitle();
            BuildSquad();
            notice = Letter(canvas, "Status", TC, 0, -16, 940, 43, 18, "", Cream, true);
            BuildModals();
            SetFocus(solo.gameObject);
        }

        private RectTransform Layer(string name)
        {
            var layer = ui.Place(canvas, name, C, 0, 0, 0, 0);
            Fit(layer);
            return layer;
        }

        private TextMeshProUGUI Letter(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h,
            float size, string value = "", Color? color = null, bool centered = false)
        {
            var label = ui.Text(parent, name, anchor, x, y, w, h, size, value, color, true,
                centered ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft);
            label.enableAutoSizing = true;
            label.fontSizeMin = size * .72f;
            label.fontSizeMax = size;
            label.overflowMode = TextOverflowModes.Overflow;
            return label;
        }

        private RectTransform Card(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h)
        {
            var root = ui.Place(parent, name, anchor, x, y, w, h);
            ui.Art(root, theme.panel, Color.white, true);
            ui.Art(root, "Inner shade", C, 0, 0, w - 20, h - 20, theme.solid, Navy).raycastTarget = true;
            var border = ui.Place(root, "Inner bevel", C, 0, 0, w - 14, h - 14);
            ui.Art(border, theme.panel, new Color(1, 1, 1, .24f), true);
            return root;
        }

        private Button Action(Transform parent, string label, Vector2 anchor, float x, float y, float w, float h,
            UnityEngine.Events.UnityAction click, bool primary = false, float size = 24)
        {
            var button = ui.Button(parent, label, anchor, x, y, w, h, click, size);
            var text = Label(button);
            text.rectTransform.sizeDelta = new Vector2(w - 68, h - 10);
            text.enableAutoSizing = true;
            text.fontSizeMin = size * .7f;
            text.fontSizeMax = size;
            text.overflowMode = TextOverflowModes.Overflow;
            if (primary)
            {
                button.image.color = Gold;
                var shape = ui.Panel(button.transform, "Gold bevel", C, 0, 0, w - 18, h - 14, theme.ribbon);
                shape.SetSiblingIndex(0);
                shape.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                var surface = ui.Art(shape, "Imperial gold", C, 0, 0, w - 18, h - 14, theme.solid, Gold);
                button.targetGraphic = surface;
                text.color = Navy;
            }
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Cream;
            colors.selectedColor = new Color32(155, 235, 255, 255);
            colors.pressedColor = new Color32(213, 167, 69, 255);
            colors.disabledColor = new Color32(133, 143, 167, 255);
            button.colors = colors;
            return button;
        }

        private static TextMeshProUGUI Label(Button button) => button.GetComponentInChildren<TextMeshProUGUI>();
        private static void SetFocus(GameObject obj)
        {
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(obj);
        }

        private TMP_InputField Input(Transform parent, string name, string placeholder, float x, float y, float w, int limit)
        {
            var rect = ui.Panel(parent, name, TL, x, y, w, 52, theme.ribbon);
            var frame = rect.GetComponent<Image>();
            frame.raycastTarget = true;
            var inset = ui.Place(rect, "Viewport", C, 0, 0, w - 48, 42);
            inset.gameObject.AddComponent<RectMask2D>();
            var text = Letter(inset, "Value", C, 0, 0, w - 52, 42, 23);
            var hint = Letter(inset, "Placeholder", C, 0, 0, w - 52, 42, 22, placeholder, theme.muted);
            var field = rect.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = frame;
            field.textViewport = inset;
            field.textComponent = text;
            field.placeholder = hint;
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.characterLimit = limit;
            return field;
        }

        private void BuildTitle()
        {
            var emblem = Card(title, "GameEmblem", TL, 64, -76, 608, 241);
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -256 + i * 62 : 194 + (i - 2) * 62;
                var seal = ui.Place(emblem, Worlds[i], C, x, -53, 54, 54);
                ui.Art(seal, theme.disc, Color.white);
                ui.Art(seal, "Seal", C, 0, 0, 31, 31, theme.emblems[i], Color.white);
                ui.Art(seal, "Rim", C, 0, 0, 54, 54, theme.ring, Color.white);
            }
            ui.Art(emblem, "Crown", TC, 0, -17, 35, 28, theme.abilities[3], Cream);
            var hora = Letter(emblem, "Hora de", TC, 0, -45, 480, 51, 45, "HORA DE", Cream, true);
            var aventura = Letter(emblem, "Aventura", TC, 0, -83, 510, 71, 68, "AVENTURA", Gold, true);
            hora.outlineWidth = aventura.outlineWidth = .15f;
            var ribbon = ui.Panel(emblem, "Nameplate", TC, 0, -155, 290, 63, theme.ribbon);
            var sub = Letter(ribbon, "Fractured Realms", C, 0, 0, 252, 42, 22, "FRACTURED REALMS", Cream, true);
            sub.characterSpacing = 3.5f;
            var main = Card(title, "MainMenu", TL, 64, -333, 608, 630);
            Letter(main, "Alias label", TL, 36, -20, 480, 31, 19, "Alias del aventurero", Cream);
            alias = Input(main, "Alias", "Escribe tu nombre", 35, -53, 538, 18);
            alias.onEndEdit.AddListener(session.SetLobbyAlias);
            solo = Action(main, "Jugar en solitario", TL, 35, -123, 538, 90, () => { preview = true; feedback = null; }, true, 28);
            soloLabel = Label(solo);
            soloLabel.rectTransform.anchoredPosition = new Vector2(0, 14);
            soloLabel.rectTransform.sizeDelta = new Vector2(470, 37);
            progress = Letter(solo.transform, "Campaign progress", C, 0, -19, 466, 28, 18, "", Blue, true);
            Action(main, "Crear sala cooperativa (1–5 jugadores)", TL, 35, -226, 538, 66, () => ShowModal(createPane));
            Action(main, "Unirse a una sala", TL, 35, -304, 538, 66, () => ShowModal(joinPane));
            Action(main, "Guía de controles y reinos", TL, 35, -382, 538, 66, () => ShowModal(guidePane));
            Action(main, "Salir del juego", TL, 35, -532, 538, 56, Application.Quit, false, 22);
            ui.Art(main, "Filigree", C, 0, -174, 345, 18, theme.ornament, Gold);
        }

        private void BuildSquad()
        {
            for (int i = 0; i < plateRoots.Length; i++)
            {
                plateRoots[i] = ui.Panel(squad, $"Stage name {i + 1}", C, 0, 0, 148, 40, theme.ribbon);
                plateNames[i] = Letter(plateRoots[i], "Name", C, 0, 0, 122, 28, 17, "", Cream, true);
            }
            var detail = Card(squad, "HeroDetail", TL, 36, -90, 360, 543);
            Letter(detail, "Heading", TL, 24, -20, 312, 40, 22, "Ficha del héroe", Cream);
            selectedFace = ui.Portrait(detail, TC, 0, -74, 124);
            heroName = Letter(detail, "Hero", TC, 0, -203, 316, 43, 33, "", Cream, true);
            heroStats = Letter(detail, "Role and health", TC, 0, -247, 318, 57, 19, "", theme.muted, true);
            for (int i = 0; i < 4; i++)
            {
                int col = i % 2, row = i / 2;
                float x = 96 + col * 168, y = -321 - row * 100;
                var medal = ui.Place(detail, $"Ability {i + 1}", TL, x - 31, y, 62, 62);
                ui.Art(medal, theme.disc, Color.white);
                ui.Art(medal, "Icon", C, 0, 0, 36, 36, theme.abilities[i], i == 3 ? Cream : theme.cyan);
                ui.Art(medal, "Rim", C, 0, 0, 62, 62, theme.ring, Color.white);
                skills[i] = Letter(detail, $"Ability name {i + 1}", TL, x - 72, y - 64, 144, 28, 18, "", theme.paper, true);
            }

            var party = Card(squad, "Party", TR, -36, -90, 363, 543);
            squadCount = Letter(party, "Squad count", TL, 26, -20, 307, 44, 25, "", Cream);
            for (int i = 0; i < 5; i++)
            {
                var row = ui.Panel(party, $"Member {i + 1}", TL, 23, -78 - i * 69, 317, 60, theme.ribbon);
                memberPortraits[i] = ui.Portrait(row, TL, 10, -7, 46);
                members[i] = Letter(row, "Name", TL, 68, -6, 187, 26, 20);
                memberStates[i] = Letter(row, "Ready status", TL, 68, -31, 218, 21, 16);
                memberCrowns[i] = ui.Art(row, "Host crown", TR, -17, -17, 25, 25, theme.abilities[3], Cream);
            }
            roomCode = Letter(party, "Room code", TL, 28, -426, 307, 40, 19, "", theme.cyan, true);
            copy = Action(party, "Copiar código", TL, 22, -473, 319, 49, CopyCode, false, 20);
            copyLabel = Label(copy);

            var selector = Card(squad, "HeroSelector", BC, 0, 27, 1076, 202);
            for (int i = 0; i < 5; i++)
            {
                int slot = i;
                var choice = Action(selector, RealmSession.HeroName(i), TL, 19 + 211 * i, -15, 193, 150,
                    () => SelectHero(slot), false, 20);
                heroButtons[i] = choice;
                ui.Portrait(choice.transform, TC, 0, -9, 83).sprite = theme.portraits[i];
                var name = Label(choice);
                name.rectTransform.anchoredPosition = new Vector2(0, -28);
                name.rectTransform.sizeDelta = new Vector2(162, 29);
                heroLevels[i] = Letter(choice.transform, "Level", C, 0, -51, 155, 22, 16, "", Cream, true);
                heroStates[i] = Letter(selector, $"Selection {i + 1}", TL, 19 + 211 * i, -168, 193, 24, 15, "", theme.cyan, true);
            }
            back = Action(squad, "Volver al inicio", BL, 36, 41, 342, 60, Back, false, 22);
            ready = Action(squad, "Marcar listo", BR, -36, 110, 342, 60, ToggleReady, false, 23);
            readyLabel = Label(ready);
            launch = Action(squad, "¡ENTRAR A OOO!", BR, -36, 41, 342, 60, Enter, true, 24);
        }

        private void BuildModals()
        {
            modal = Layer("Modal");
            var shade = ui.Art(modal, theme.solid, new Color(.025f, .04f, .09f, .86f));
            shade.raycastTarget = true;
            createPane = Card(modal, "CreateRoom", C, 0, 0, 682, 382);
            Letter(createPane, "Heading", TC, 0, -36, 600, 66, 39, "Crear sala cooperativa", Cream, true);
            Letter(createPane, "Capacity", TC, 0, -107, 575, 37, 20, "Elige una conexión para 1–5 aventureros", theme.muted, true);
            openLan = Action(createPane, "Red local (LAN)", TL, 42, -166, 598, 64, CreateLan, true);
            openRelay = Action(createPane, "Internet (Unity Relay)", TL, 42, -239, 598, 62, CreateRelay);
            Action(createPane, "Volver", BC, 0, 24, 200, 43, HideModal, false, 19);

            joinPane = Card(modal, "JoinRoom", C, 0, 0, 698, 365);
            Letter(joinPane, "Heading", TC, 0, -30, 624, 65, 38, "Unirse a una sala", Cream, true);
            Letter(joinPane, "Instruction", TC, 0, -104, 624, 48, 22, "Pega el código Relay o el código LAN que empieza por L-.", theme.muted, true);
            code = Input(joinPane, "JoinCode", "Código de sala", 40, -169, 618, 64);
            connect = Action(joinPane, "Conectar", TL, 40, -244, 618, 58, Join, true);
            code.onSubmit.AddListener(_ => { if (modal.gameObject.activeSelf && joinPane.gameObject.activeSelf && connect.interactable) Join(); });
            Action(joinPane, "Volver", BC, 0, 20, 200, 38, HideModal, false, 19);

            guidePane = Card(modal, "ControlsGuide", C, 0, 0, 1232, 735);
            Letter(guidePane, "Heading", TC, 0, -31, 1080, 70, 49, "Guía de controles y reinos", Cream, true);
            Letter(guidePane, "Controls", TL, 46, -118, 470, 43, 25, "CONTROLES", Cream);
            Letter(guidePane, "Worlds", TL, 620, -118, 550, 43, 25, "LOS CUATRO REINOS", Cream);
            string[] bindingNames = { "Ataque", "Especial", "Habilidad", "Definitiva", "Interactuar", "Curación" };
            int[] icons = { 0, 1, 2, 3, 6, 5 };
            for (int i = 0; i < 6; i++)
            {
                float y = -174 - i * 48;
                ui.Art(guidePane, "Control icon", TL, 49, y - 3, 27, 27, theme.abilities[icons[i]], i == 3 ? Gold : theme.cyan);
                Letter(guidePane, "Action", TL, 90, y, 214, 42, 22, bindingNames[i]);
                var key = ui.Panel(guidePane, "Binding", TL, 330, y - 2, 192, 38, theme.ribbon);
                guideKeys[i] = Letter(key, "Key", C, 0, 0, 167, 33, 19, "", Cream, true);
            }
            var map = controls.FindActionMap("Personaje", true);
            string Key(string name) => map.FindAction(name, true).GetBindingDisplayString(0);
            string movement = string.Join(" ", map.FindAction("Move", true).bindings
                .Where(b => b.isPartOfComposite && b.effectivePath.StartsWith("<Keyboard>"))
                .Select(b => b.effectivePath.Split('/')[^1].ToUpperInvariant()).Distinct());
            Letter(guidePane, "Movement", TL, 48, -478, 509, 35, 19, $"Moverse   {movement}", theme.muted);
            Letter(guidePane, "Mobility", TL, 48, -517, 509, 37, 19, $"Saltar   {Key("Jump")}     Correr   {Key("Sprint")}     Esquivar   {Key("Dodge")}", theme.muted);
            Letter(guidePane, "Camera", TL, 48, -556, 509, 35, 19, "Cámara   Clic der. + movimiento del ratón", theme.muted);
            for (int i = 0; i < 4; i++)
            {
                float y = -169 - i * 104;
                var row = ui.Panel(guidePane, Worlds[i], TL, 620, y, 558, 92, theme.panel);
                ui.Art(row, "Realm seal", TL, 19, -17, 51, 52, theme.emblems[i], Color.white);
                Letter(row, "Realm", TL, 87, -9, 440, 31, 23, Worlds[i], Cream);
                var desc = Letter(row, "Description", TL, 87, -42, 426, 42, 18, WorldNotes[i], theme.muted);
                desc.textWrappingMode = TextWrappingModes.Normal;
            }
            Action(guidePane, "Volver al inicio", BC, 0, 27, 267, 54, HideModal, false, 22);
            modal.gameObject.SetActive(false);
            squad.gameObject.SetActive(false);
        }

        private void ShowModal(RectTransform pane)
        {
            feedback = null;
            previousFocus = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
            modal.gameObject.SetActive(true);
            titleGroup.interactable = false;
            squadGroup.interactable = false;
            createPane.gameObject.SetActive(pane == createPane);
            joinPane.gameObject.SetActive(pane == joinPane);
            guidePane.gameObject.SetActive(pane == guidePane);
            if (pane == joinPane) SetFocus(code.gameObject);
            else SetFocus(pane.GetComponentInChildren<Button>().gameObject);
        }

        private void HideModal()
        {
            modal.gameObject.SetActive(false);
            titleGroup.interactable = true;
            squadGroup.interactable = true;
            if (!session.IsConnectedToRoom && !preview && !leaving)
                title.gameObject.SetActive(true);
            SetFocus(previousFocus);
        }

        private void ApplyName()
        {
            session.SetLobbyAlias(alias.text);
            feedback = null;
        }

        private void CreateLan()
        {
            ApplyName();
            if (!session.OpenLocalRoom()) feedback = "No se pudo abrir la sala LAN. Comprueba tu red local.";
        }

        private async void CreateRelay()
        {
            ApplyName();
            await session.OpenInternet();
        }

        private async void Join()
        {
            string value = code.text.Trim();
            if (value.Length == 0) { feedback = "Introduce un código de sala."; return; }
            ApplyName();
            if (value.StartsWith("L-", System.StringComparison.Ordinal))
            {
                if (!session.JoinLocalRoom(value)) feedback = "Código LAN inválido o sala inaccesible.";
            }
            else await session.JoinInternet(value.ToUpperInvariant());
        }

        private void SelectHero(int slot)
        {
            session.ChooseHero(slot);
            if (RealmSession.InRoom) pendingHero = slot;
        }

        private void CopyCode()
        {
            if (session.RoomCode.Length == 0) return;
            GUIUtility.systemCopyBuffer = session.RoomCode;
            copiedUntil = Time.unscaledTime + 1.7f;
        }

        private void ToggleReady()
        {
            var own = session.LobbyView.players.FirstOrDefault(p => p.own);
            if (own != null) session.SetReady(!own.ready);
        }

        private void Enter()
        {
            ApplyName();
            if (RealmSession.InRoom) session.LaunchLobby();
            else RealmSession.PlayOffline();
        }

        private async void Back()
        {
            feedback = null;
            preview = false;
            pendingHero = -1;
            bool returnFromRoom = RealmSession.InRoom;
            if (returnFromRoom)
            {
                leaving = true;
                await session.Leave();
                if (!this) return;
                leaving = false;
            }
            SetFocus(solo.gameObject);
        }

        private void RefreshInterface(RealmSession.LobbySnapshot state, int selected, bool inRoom, bool launching)
        {
            bool connected = session.IsConnectedToRoom;
            bool onStage = connected || preview || leaving;
            bool modalOpen = modal.gameObject.activeSelf;
            if (connected && modalOpen)
            {
                HideModal();
                modalOpen = false;
            }
            bool showSquad = onStage && !launching;
            if (showSquad != squad.gameObject.activeSelf)
            {
                squad.gameObject.SetActive(showSquad);
                if (showSquad) SetFocus(heroButtons[selected].gameObject);
            }
            title.gameObject.SetActive(!onStage && !launching && !modalOpen);
            if (!onStage && wasOnStage) SetFocus(solo.gameObject);
            wasOnStage = onStage;
            titleGroup.interactable = !modalOpen;
            squadGroup.interactable = !modalOpen;
            bool canConnect = !inRoom && !leaving;
            connect.interactable = openLan.interactable = openRelay.interactable = canConnect;
            Set(notice, launching ? "Abriendo el portal a Ooo…" : leaving ? "Cerrando la sala…" :
                inRoom && !connected ? "Conectando…" : feedback ?? (inRoom || session.StatusText == "Sala abierta" ? "" : session.StatusText));
            if (notice.transform.GetSiblingIndex() != canvas.childCount - 1)
                notice.transform.SetAsLastSibling();

            var campaign = QuestCampaign.Current;
            if (lastCampaign != campaign || Time.unscaledTime >= nextSummary)
            {
                lastCampaign = campaign;
                nextSummary = Time.unscaledTime + .35f;
                var summary = campaign.LobbyProgress;
                Set(soloLabel, summary.Level > 1 || summary.Completed > 0 || summary.Seals > 0
                    ? "Continuar campaña" : "Jugar en solitario");
                Set(progress, $"Niv. máx. {summary.Level}    |    Sellos {summary.Seals}/4    |    Misiones {summary.Completed}/{summary.Total}");
                for (int i = 0; i < 5; i++) Set(heroLevels[i], $"Niv. {campaign.Progress(i).Level}");
            }
            if (bindings.Refresh(controls))
                for (int i = 0; i < guideKeys.Length; i++) Set(guideKeys[i], bindings.Labels[i]);

            if (!showSquad) return;
            var own = state.players.FirstOrDefault(p => p.own);
            if (pendingHero == selected) pendingHero = -1;
            Set(squadCount, $"ESCUADRA ({state.players.Length}/5)");
            Set(roomCode, session.RoomCode.Length > 0 ? session.RoomCode : "Selección en solitario");
            copy.gameObject.SetActive(connected);
            copy.interactable = connected && session.RoomCode.Length > 0;
            Set(copyLabel, Time.unscaledTime < copiedUntil ? "¡Copiado!" : "Copiar código");
            ready.gameObject.SetActive(connected);
            ready.interactable = own != null && !leaving;
            ready.image.color = own?.ready == true ? theme.green : Color.white;
            Set(readyLabel, own?.ready == true ? "Listo" : "En espera · Marcar listo");
            launch.gameObject.SetActive(!inRoom || session.IsHost);
            launch.interactable = !leaving && (!inRoom || session.CanLaunch);
            launch.targetGraphic.color = launch.interactable ? Gold : theme.muted;
            for (int i = 0; i < 5; i++)
            {
                var occupier = state.players.FirstOrDefault(p => p.slot == i);
                bool taken = occupier != null && !occupier.own;
                heroButtons[i].interactable = !leaving && !taken;
                heroButtons[i].image.color = i == selected ? theme.cyan : Color.white;
                Set(heroStates[i], taken ? "Ocupado" : i == selected ? "Seleccionado" : i == pendingHero ? "Confirmando…" : "");
                heroStates[i].color = taken ? Amber : theme.cyan;
                var member = i < state.players.Length ? state.players[i] : null;
                memberPortraits[i].sprite = member != null ? theme.portraits[member.slot] : theme.disc;
                Set(members[i], member == null ? "Plaza libre" : member.alias);
                Set(memberStates[i], member == null ? "" :
                    $"{RealmSession.HeroName(member.slot)} · {(member.ready ? "Listo" : "En espera")}");
                memberStates[i].color = member?.ready == true ? theme.green : Amber;
                memberCrowns[i].enabled = member?.host == true;
                plateRoots[i].gameObject.SetActive(member != null);
                if (member != null)
                {
                    Set(plateNames[i], member.alias);
                    plateNames[i].color = member.ready ? theme.green : Cream;
                }
            }
            var hero = campaign.Progress(selected);
            Set(heroStats, $"{Roles[selected]}\nNiv. {hero.Level}   |   Salud máx. {hero.MaximumHealth}");
            if (lastHero == selected) return;
            lastHero = selected;
            selectedFace.sprite = theme.portraits[selected];
            Set(heroName, RealmSession.HeroName(selected));
            var profile = profiles[selected];
            Set(skills[0], profile.basic.label);
            Set(skills[1], profile.special.label);
            Set(skills[2], profile.ability.label);
            Set(skills[3], profile.ultimate.label);
        }
    }
}
