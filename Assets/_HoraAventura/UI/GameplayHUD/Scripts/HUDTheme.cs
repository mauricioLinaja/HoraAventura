using TMPro;
using UnityEngine;
namespace HoraAventura
{
    public sealed class HUDTheme : ScriptableObject
    {
        public TMP_FontAsset font;
        public Sprite panel, ribbon, disc, ring, mask, bar, ornament, cone, solid;
        public Sprite[] portraits, abilities, emblems, markers;
        public GameObject partySlot, objectiveRow, abilitySlot, minimapMarker;
        public MinimapRealmConfig[] maps;
        public Color gold = new Color32(227, 182, 91, 255);
        public Color paper = new Color32(239, 242, 252, 255);
        public Color muted = new Color32(182, 199, 224, 255);
        public Color green = new Color32(57, 220, 101, 255);
        public Color cyan = new Color32(44, 226, 255, 255);
        public Color violet = new Color32(143, 68, 253, 255);
        public Color danger = new Color32(249, 80, 91, 255);
    }
}
