using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HoraAventura
{
    internal sealed class HudUI
    {
        internal static readonly Vector2 TL = new(0, 1), TR = new(1, 1), BL = new(0, 0),
            BR = new(1, 0), TC = new(.5f, 1), BC = new(.5f, 0), C = new(.5f, .5f);
        internal readonly HUDTheme Theme;
        internal HudUI(HUDTheme theme) => Theme = theme;

        internal RectTransform Place(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h, GameObject template = null)
        {
            var obj = template ? Object.Instantiate(template, parent) : new GameObject(name, typeof(RectTransform));
            obj.name = name;
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        internal static void Fit(RectTransform rect, float inset = 0)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        internal UnityEngine.UI.Image Art(RectTransform rect, Sprite sprite, Color color, bool sliced = false)
        {
            if (!rect.TryGetComponent(out UnityEngine.UI.Image image)) image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            image.type = sliced ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            return image;
        }
        internal UnityEngine.UI.Image Art(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h, Sprite sprite, Color color) =>
            Art(Place(parent, name, anchor, x, y, w, h), sprite, color);
        internal RectTransform Panel(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h, Sprite sprite = null)
        {
            var rect = Place(parent, name, anchor, x, y, w, h);
            Art(rect, sprite ? sprite : Theme.panel, Color.white, true);
            return rect;
        }

        internal TextMeshProUGUI Text(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h,
            float size, string value = "", Color? tint = null, bool bold = false, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft)
        {
            var text = Place(parent, name, anchor, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = Theme.font;
            text.fontSize = size;
            text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            text.alignment = align;
            text.color = tint ?? Theme.paper;
            text.raycastTarget = false;
            text.richText = false;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.text = value;
            return text;
        }

        internal UnityEngine.UI.Button Button(Transform parent, string label, Vector2 anchor, float x, float y, float w, float h,
            UnityEngine.Events.UnityAction click, float size = 19)
        {
            var rect = Panel(parent, label, anchor, x, y, w, h, Theme.ribbon);
            var image = rect.GetComponent<UnityEngine.UI.Image>();
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.highlightedColor = new Color32(238, 219, 161, 255);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color32(197, 162, 99, 255);
            button.colors = colors;
            button.onClick.AddListener(click);
            Text(rect, "Label", C, 0, 0, w - 10, h, size, label, Theme.paper, true, TextAlignmentOptions.Center);
            return button;
        }

        internal UnityEngine.UI.Image Portrait(Transform parent, Vector2 anchor, float x, float y, float size)
        {
            var plate = Place(parent, "Portrait", anchor, x, y, size, size);
            Art(plate, Theme.disc, Color.white);
            var mask = Place(plate, "Crop", C, 0, 0, size - 10, size - 10);
            Art(mask, Theme.mask, Color.white);
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var face = Art(mask, "Hero", C, 0, 0, size - 9, size - 9, null, Color.white);
            Art(plate, "Gold rim", C, 0, 0, size, size, Theme.ring, Color.white);
            return face;
        }

        internal UnityEngine.UI.Image Meter(Transform parent, Vector2 anchor, float x, float y, float w, float h, Color tint)
        {
            var backing = Panel(parent, "Meter", anchor, x, y, w, h, Theme.bar);
            var fill = Art(backing, "Fill", TL, 2, -2, w - 4, h - 4, Theme.solid, tint);
            fill.type = UnityEngine.UI.Image.Type.Filled;
            fill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            return fill;
        }

        internal static void Set(TextMeshProUGUI text, string value)
        {
            value ??= "";
            if (text.text != value) text.text = value;
        }
        internal static Color HealthColor(HUDTheme t, float amount) => amount < .25f ? t.danger : t.green;
    }
}
