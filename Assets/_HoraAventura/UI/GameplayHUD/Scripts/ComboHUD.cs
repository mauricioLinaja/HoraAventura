using TMPro;
using UnityEngine;

namespace HoraAventura
{
    internal sealed class ComboHUD
    {
        private readonly RectTransform panel;
        private readonly CanvasGroup opacity;
        private readonly TextMeshProUGUI hits, damage;
        private int lastHits, lastDamage;

        internal ComboHUD(HudUI ui, Transform parent)
        {
            var middleRight = new Vector2(1,.5f);
            panel = ui.Panel(parent,"Combo",middleRight,-28,-70,230,79,ui.Theme.ribbon);
            opacity = panel.gameObject.AddComponent<CanvasGroup>();
            hits = ui.Text(panel,"Golpes",HudUI.C,0,16,202,44,28,"",ui.Theme.gold,true,TextAlignmentOptions.Center);
            damage = ui.Text(panel,"Daño acumulado",HudUI.C,0,-15,200,28,17,"",ui.Theme.paper,false,TextAlignmentOptions.Center);
            hits.overflowMode = TextOverflowModes.Overflow;
            panel.gameObject.SetActive(false);
        }

        internal void Refresh(PlayerCombat combat, bool visible)
        {
            float age = Time.time-combat.LastImpact;
            bool show = visible && combat.ComboHits >= 2 && age < 3;
            if (panel.gameObject.activeSelf != show) panel.gameObject.SetActive(show);
            if (!show) return;
            if (lastHits != combat.ComboHits)
            {
                lastHits = combat.ComboHits;
                hits.SetText("{0} GOLPES",lastHits);
            }
            if (lastDamage != combat.ComboDamage)
            {
                lastDamage = combat.ComboDamage;
                damage.SetText("Daño acumulado {0}",lastDamage);
            }
            opacity.alpha = Mathf.Clamp01((3-age)*3.3f);
            panel.localScale = Vector3.one*(1+.19f*Mathf.Clamp01(1-age*7f));
        }
    }
}
