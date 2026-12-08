using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static HoraAventura.HudUI;

namespace HoraAventura
{
    internal readonly struct MinimapMarker
    {
        internal readonly Vector3 Position;
        internal readonly int Kind, Slot;
        internal MinimapMarker(Vector3 position, int kind, int slot = -1)
        {
            Position = position;
            Kind = kind;
            Slot = slot;
        }
    }

    internal sealed class CompassHUD
    {
        private const float Width = 590, Field = 122;
        private readonly HudUI ui;
        private readonly RectTransform root;
        private readonly TextMeshProUGUI[] directions = new TextMeshProUGUI[8];
        private readonly UnityEngine.UI.Image[] pins = new UnityEngine.UI.Image[18];
        private readonly RectTransform[] ticks = new RectTransform[24];
        internal CompassHUD(HudUI ui, Transform parent)
        {
            this.ui = ui;
            root = ui.Place(parent, "CompassHUD", TC, 0, -13, Width, 69);
            ui.Art(root, "Rule", TC, 0, -40, Width, 2, ui.Theme.solid, new Color(.75f,.84f,1,.85f));
            ui.Art(root, "West finial", TC, -Width / 2, -36, 11, 10, ui.Theme.ornament, ui.Theme.muted);
            ui.Art(root, "East finial", TC, Width / 2, -36, 11, 10, ui.Theme.ornament, ui.Theme.muted);
            string[] labels = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
            for (int i = 0; i < directions.Length; ++i)
                directions[i] = ui.Text(root, labels[i], TC, 0, 4, 51, 36, 21, labels[i], ui.Theme.paper, true,
                    TextAlignmentOptions.Center);
            foreach (var label in directions) label.outlineWidth = .17f;
            for (int i = 0; i < ticks.Length; ++i)
                ticks[i] = ui.Art(root, "Tick", TC, 0, -35, 2, i % 3 == 0 ? 12 : 6, ui.Theme.solid, ui.Theme.muted).rectTransform;
            for (int i = 0; i < pins.Length; ++i)
                pins[i] = ui.Art(root, "Compass marker", TC, 0, -51, 18, 18, null, Color.white);
            ui.Art(root, "Heading needle", TC, 0, -31, 21, 21, ui.Theme.ornament, ui.Theme.gold);
        }

        internal void Show(bool visible) => root.gameObject.SetActive(visible);

        internal void Refresh(float yaw, Vector3 origin, List<MinimapMarker> markers)
        {
            for (int i = 0; i < directions.Length; i++)
            {
                float angle = Mathf.DeltaAngle(yaw, i * 45f);
                var mark = directions[i];
                mark.gameObject.SetActive(Mathf.Abs(angle) <= Field * .5f);
                mark.rectTransform.anchoredPosition = new Vector2(angle * Width / Field, 0);
                mark.color = Mathf.Abs(angle) < 13 ? ui.Theme.gold : ui.Theme.paper;
                mark.fontSize = Mathf.Abs(angle) < 13 ? 27 : 21;
            }
            foreach (var label in directions) label.outlineWidth = .17f;
            for (int i = 0; i < ticks.Length; ++i)
            {
                float angle = Mathf.DeltaAngle(yaw, i * 15);
                ticks[i].gameObject.SetActive(Mathf.Abs(angle) <= Field * .5f);
                ticks[i].anchoredPosition = new Vector2(angle * Width / Field, i % 3 == 0 ? -35f : -38f);
            }
            int count = 0;
            for (int i = 0; i < markers.Count && count < pins.Length; ++i)
            {
                var marker = markers[i];
                Vector3 delta = marker.Position - origin;
                if (marker.Kind != 0 && delta.sqrMagnitude > 230f * 230f) continue;
                float angle = Mathf.DeltaAngle(yaw, Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg);
                if (Mathf.Abs(angle) > Field * .5f && marker.Kind != 0) continue;
                var pin = pins[count++];
                pin.sprite = ui.Theme.markers[marker.Kind == 4 ? 8 : marker.Kind];
                pin.color = MinimapController.PinColor(ui.Theme, marker);
                pin.rectTransform.anchoredPosition = new Vector2(Mathf.Clamp(angle, -Field * .49f, Field * .49f) * Width / Field, -49);
                pin.gameObject.SetActive(true);
            }
            for (int i = count; i < pins.Length; ++i) pins[i].gameObject.SetActive(false);
        }
    }

    internal sealed class MinimapController
    {
        private const float Diameter = 288, Radius = 133;
        private readonly HudUI ui;
        private readonly RawImage image, overview;
        private readonly RectTransform cone, overviewPanel;
        private readonly UnityEngine.UI.Image hero;
        private readonly UnityEngine.UI.Image[] dots = new UnityEngine.UI.Image[32], overviewDots = new UnityEngine.UI.Image[96];
        private readonly UnityEngine.UI.Image[] trail = new UnityEngine.UI.Image[8];
        private readonly UnityEngine.UI.Image overviewHero;
        private readonly TMPro.TextMeshProUGUI sealText;
        private readonly TMPro.TextMeshProUGUI[] questLabels = new TMPro.TextMeshProUGUI[9];
        private readonly GameObject[] questRows = new GameObject[9];
        private readonly List<string> questIds = new(32);
        private int questPage;
        private int teammateSlot = -1;
        private TMPro.TextMeshProUGUI teammateTravel;
        private int shownSeals = -1;
        internal string TrackedQuest { get; private set; }
        private float range = 112;
        internal bool Open => overviewPanel.gameObject.activeSelf;

        internal MinimapController(HudUI ui, Transform parent, Transform modalLayer)
        {
            this.ui = ui;
            var map = ui.Place(parent, "MinimapController", TR, -44, -25, Diameter, Diameter);
            ui.Art(map, ui.Theme.disc, Color.white);
            var crop = ui.Place(map, "Circular mask", C, 0, 0, Diameter - 12, Diameter - 12);
            ui.Art(crop, ui.Theme.mask, Color.white);
            crop.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            image = ui.Place(crop, "Baked realm map", C, 0, 0, Diameter - 12, Diameter - 12).gameObject.AddComponent<RawImage>();
            image.raycastTarget = false;
            cone = ui.Place(crop, "View bearing", C, 0, 0, 148, 148);
            ui.Art(cone, "FOV", BL, 0, 0, 148, 148, ui.Theme.cone, Color.white);
            for (int i = 0; i < trail.Length; ++i)
                trail[i] = ui.Art(crop, "Objective trail", C, 0, 0, 6, 6, ui.Theme.mask, ui.Theme.paper);
            SetupDots(crop, dots);
            hero = ui.Portrait(crop, C, 0, 0, 39);
            ui.Art(map, "Rim", C, 0, 0, Diameter, Diameter, ui.Theme.ring, Color.white);
            var north = ui.Place(map, "North", TC, 0, 9, 39, 39);
            ui.Art(north, ui.Theme.disc, Color.white);
            ui.Text(north, "N", C, 0, 0, 39, 39, 23, "N", ui.Theme.gold, true, TextAlignmentOptions.Center);
            ui.Button(map, "M", TR, 18, 1, 42, 40, Toggle);
            ui.Button(map, "+", BL, -25, 62, 41, 38, () => range = Mathf.Max(45, range / 1.35f), 26);
            ui.Button(map, "-", BL, -25, 24, 41, 38, () => range = Mathf.Min(310, range * 1.35f), 26);

            overviewPanel = ui.Panel(modalLayer, "Mapa de Ooo", C, 0, 0, 1190, 872);
            ui.Text(overviewPanel, "Title", TL, 33, -18, 600, 48, 32, "Mapa de Ooo", ui.Theme.gold, true);
            var paper = ui.Place(overviewPanel, "World map", BC, -193, 31, 730, 730);
            overview = paper.gameObject.AddComponent<RawImage>();
            overview.raycastTarget = false;
            SetupDots(paper, overviewDots);
            overviewHero = ui.Portrait(paper, C, 0, 0, 44);
            ui.Button(overviewPanel, "Cerrar · M", TR, -26, -23, 145, 41, Toggle);
            sealText = ui.Text(overviewPanel, "Sellos", TR, -175, -20, 270, 46, 22, tint: ui.Theme.gold);
            ui.Text(overviewPanel, "Reinos", TL, 32, -68, 750, 56, 16,
                "Reino Dulce · Reino Helado · Reino de Fuego · Nocheosfera · Cruce Central");
            ui.Text(overviewPanel, "Leyenda", TL, 785, -85, 360, 96, 17,
                "Misiones: ! disponible · * objetivo · + entrega\nAzul: compañero · Cian: baliza\nDorado: paso o portal");
            for (int i = 0; i < questLabels.Length; i++)
            {
                int row = i;
                var button = ui.Button(overviewPanel, " ", TR, -28, -187-i*59, 355, 51, () =>
                {
                    int index = questPage * questRows.Length + row;
                    if (index >= questIds.Count) return;
                    TrackedQuest = questIds[index];
                    Hide();
                }, 16);
                questRows[i] = button.gameObject;
                questLabels[i] = button.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            }
            ui.Button(overviewPanel, "Anterior", TR, -212, -740, 165, 44, () => questPage = Mathf.Max(0, questPage-1));
            ui.Button(overviewPanel, "Siguiente", TR, -28, -740, 165, 44,
                () => questPage = Mathf.Min(Mathf.Max(0, (questIds.Count-1)/questRows.Length), questPage+1));
            string[] destinations = { "Dulce", "Helado", "Fuego", "Nocheosfera" };
            for (byte i = 0; i < destinations.Length; i++)
            {
                byte destination = i;
                ui.Button(overviewPanel, destinations[i], TL, 40 + i * 178, -120, 168, 40,
                    () => { RealmSession.RequestMapTravel(destination); Hide(); }, 16);
            }
            teammateTravel = ui.Button(overviewPanel, "Viajar con compañero", TR, -28, -792, 355, 44, () =>
            {
                if (teammateSlot < 0) return;
                RealmSession.RequestMapTravel((byte)(4 + teammateSlot));
                Hide();
            }, 16).GetComponentInChildren<TMPro.TextMeshProUGUI>();
            overviewPanel.gameObject.SetActive(false);
        }

        internal void RefreshQuestList(QuestCampaign campaign)
        {
            if (!Open) return;
            teammateSlot = -1;
            for (int slot = 0; slot < 5 && RealmSession.InRoom; slot++)
                if (RealmSession.TryGetActor(slot, out var ally) && ally && !ally.IsLocal)
                { teammateSlot = slot; break; }
            var caption = teammateSlot < 0 ? "Sin compañeros conectados" :
                "Viajar junto a " + RealmSession.HeroName(teammateSlot);
            if (teammateTravel.text != caption) teammateTravel.text = caption;
            int seals = campaign.MajorSealCount;
            if (shownSeals != seals)
            {
                shownSeals = seals;
                sealText.SetText("Sellos Reales: {0} / 4", seals);
            }
            questIds.Clear();
            foreach (var quest in campaign.HudDefinitions)
            {
                var state = campaign.Status(quest.id);
                if (state is QuestStatus.Available or QuestStatus.Active or QuestStatus.Ready)
                    questIds.Add(quest.id);
            }
            questPage = Mathf.Min(questPage, Mathf.Max(0,(questIds.Count-1)/questRows.Length));
            for (int row = 0; row < questRows.Length; row++)
            {
                int index = questPage * questRows.Length + row;
                questRows[row].SetActive(index < questIds.Count);
                if (index >= questIds.Count) continue;
                foreach (var quest in campaign.HudDefinitions)
                {
                    if (quest.id != questIds[index]) continue;
                    string sign = campaign.Status(quest.id) switch
                    {
                        QuestStatus.Available => "!", QuestStatus.Ready => "+", _ => "*"
                    };
                    string label = sign + "  " + quest.title;
                    if (questLabels[row].text != label) questLabels[row].text = label;
                    break;
                }
            }
        }

        private void SetupDots(Transform parent, UnityEngine.UI.Image[] images)
        {
            for (int i = 0; i < images.Length; ++i)
                images[i] = ui.Art(ui.Place(parent, "World marker", C, 0, 0, 18, 18, ui.Theme.minimapMarker),
                    ui.Theme.markers[0], Color.white);
        }

        internal void Toggle() => overviewPanel.gameObject.SetActive(!Open);
        internal void Hide() => overviewPanel.gameObject.SetActive(false);
        internal static Color PinColor(HUDTheme theme, MinimapMarker marker) => marker.Kind switch
        {
            0 => theme.gold,
            1 => marker.Slot switch
            {
                0 => theme.cyan, 1 => new Color32(255, 209, 75, 255),
                2 => theme.green, 3 => new Color32(255, 143, 205, 255), _ => new Color32(170, 176, 255, 255)
            },
            2 => new Color32(158, 203, 255, 255),
            3 => theme.violet,
            7 => theme.danger,
            _ => theme.paper
        };

        internal void Refresh(RealmPlayer player, MinimapRealmConfig map, MinimapRealmConfig world, List<MinimapMarker> markers)
        {
            if (image.texture != map.map) image.texture = map.map;
            Vector3 position = player.transform.position;
            Vector2 center = MinimapWorldMapper.ToUV(map, position);
            float scaleX = range / map.world.width, scaleY = range / map.world.height;
            image.uvRect = new Rect(center.x - scaleX / 2, center.y - scaleY / 2, scaleX, scaleY);
            var face = ui.Theme.portraits[player.CharacterIndex];
            hero.sprite = face;
            cone.localRotation = Quaternion.Euler(0, 0, -player.CompassYaw);
            int count = 0;
            Vector2 goal = Vector2.zero;
            for (int i = 0; i < markers.Count && count < dots.Length; ++i)
            {
                var pin = markers[i];
                var offset = new Vector2(pin.Position.x - position.x, pin.Position.z - position.z) * (Diameter - 12) / range;
                if (offset.sqrMagnitude > Radius * Radius && pin.Kind != 0) continue;
                offset = Vector2.ClampMagnitude(offset, Radius - (pin.Kind == 0 ? 14 : 5));
                if (pin.Kind == 0) goal = offset;
                SetMarker(dots[count++], pin, offset);
            }
            for (int i = count; i < dots.Length; ++i) dots[i].gameObject.SetActive(false);
            for (int i = 0; i < trail.Length; ++i)
            {
                trail[i].gameObject.SetActive(goal.sqrMagnitude > 50 * 50);
                trail[i].rectTransform.anchoredPosition = goal * ((i + 2f) / (trail.Length + 3));
            }
            if (!Open) return;
            overview.texture = world.map;
            var normalized = MinimapWorldMapper.ToUV(world, position);
            overviewHero.sprite = face;
            ((RectTransform)overviewHero.transform.parent.parent).anchoredPosition =
                (normalized - new Vector2(.5f, .5f)) * 730;
            for (int i = 0; i < overviewDots.Length; ++i)
            {
                bool visible = i < markers.Count;
                if (!visible) { overviewDots[i].gameObject.SetActive(false); continue; }
                var pin = markers[i];
                var uv = MinimapWorldMapper.ToUV(world, pin.Position);
                if (uv.x < 0 || uv.x > 1 || uv.y < 0 || uv.y > 1) { overviewDots[i].gameObject.SetActive(false); continue; }
                SetMarker(overviewDots[i], pin, (uv - new Vector2(.5f, .5f)) * 730);
            }
        }

        private void SetMarker(UnityEngine.UI.Image image, MinimapMarker marker, Vector2 point)
        {
            image.sprite = ui.Theme.markers[marker.Kind == 4 ? 8 : marker.Kind];
            image.color = PinColor(ui.Theme, marker);
            image.rectTransform.anchoredPosition = point;
            image.rectTransform.sizeDelta = Vector2.one * (marker.Kind == 0 ? 30 : 17);
            image.gameObject.SetActive(true);
        }
    }
}
