using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static HoraAventura.HudUI;

namespace HoraAventura
{
    internal sealed class PlayerStatusHUD
    {
        private readonly HudUI ui;
        private readonly TextMeshProUGUI realm, meters, hero, level, health, ultimate;
        private readonly UnityEngine.UI.Image emblem, portrait, life, ultimateFill;
        private readonly UnityEngine.UI.Image[] energy = new UnityEngine.UI.Image[RealmPlayer.EnergySegments];
        private float displayed = 1;
        internal PlayerStatusHUD(HudUI ui, Transform parent)
        {
            this.ui = ui;
            var ribbon = ui.Panel(parent, "RealmBannerHUD", TL, 24, -22, 493, 62, ui.Theme.ribbon);
            emblem = ui.Art(ribbon, "Realm seal", TL, 22, -5, 64, 52, null, Color.white);
            ui.Art(ribbon, "Location", TL, 105, -19, 21, 24, ui.Theme.markers[4], ui.Theme.paper);
            realm = ui.Text(ribbon, "Realm", TL, 135, -2, 255, 59, 27, bold: true);
            realm.enableAutoSizing = true;
            realm.fontSizeMin = 19;
            realm.fontSizeMax = 27;
            meters = ui.Text(ribbon, "Distance", TR, -23, -2, 120, 59, 23, tint: ui.Theme.gold, bold: true, align: TextAlignmentOptions.MidlineRight);
            var stats = ui.Place(parent, "PlayerStatusHUD", TL, 24, -105, 525, 127);
            ui.Panel(stats, "Identity", TL, 111, -8, 411, 38);
            hero = ui.Text(stats, "Name", TL, 145, -10, 165, 34, 25, bold: true);
            hero.enableAutoSizing = true;
            hero.fontSizeMin = 16;
            hero.fontSizeMax = 25;
            ui.Art(stats, "Role", TL, 122, -16, 19, 19, ui.Theme.abilities[0], ui.Theme.gold);
            level = ui.Text(stats, "Level", TL, 299, -10, 67, 34, 19, tint: ui.Theme.gold, bold: true);
            health = ui.Text(stats, "Health", TR, -18, -10, 116, 34, 21, bold: true, align: TextAlignmentOptions.MidlineRight);
            life = ui.Meter(stats, TL, 131, -55, 391, 21, ui.Theme.green);
            ui.Panel(stats, "Energy channel", TL, 130, -84, 195, 25, ui.Theme.bar);
            ui.Art(stats, "Energy icon", TL, 133, -82, 26, 27, ui.Theme.abilities[4], ui.Theme.cyan);
            for (int i = 0; i < energy.Length; i++)
                energy[i] = ui.Meter(stats, TL, 164 + i * 51, -89, 48, 14, ui.Theme.cyan);
            ultimateFill = ui.Meter(stats, TL, 335, -83, 187, 29, ui.Theme.violet);
            ultimateFill.transform.parent.name = "Ultimate channel";
            ui.Art(stats, "Ultimate icon", TL, 341, -85, 23, 23, ui.Theme.abilities[3], new Color32(239, 227, 255, 255));
            ultimate = ui.Text(stats, "Ultimate", TL, 374, -83, 145, 28, 16, tint: ui.Theme.paper, bold: true);
            portrait = ui.Portrait(stats, TL, 0, 0, 125);
        }

        internal void Refresh(RealmPlayer player, Vector3? target, MinimapRealmConfig map)
        {
            Set(realm, player.CurrentRealmLabel);
            if (meters.gameObject.activeSelf != target.HasValue)
                meters.gameObject.SetActive(target.HasValue);
            float nameWidth = target.HasValue ? 255f : 335f;
            if (realm.rectTransform.sizeDelta.x != nameWidth)
                realm.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, nameWidth);
            if (target.HasValue)
            {
                var delta = target.Value - player.transform.position;
                meters.SetText("{0:0} m", Mathf.Sqrt(delta.x * delta.x + delta.z * delta.z));
            }
            emblem.sprite = ui.Theme.emblems[map.emblem];
            emblem.color = Color.white;
            portrait.sprite = ui.Theme.portraits[player.CharacterIndex];
            Set(hero, player.HeroLabel);
            level.SetText("Niv. {0:0}", player.Progress.Level);
            int maximum = player.MaximumHealth, current = player.CurrentHealth;
            health.SetText("{0:0} / {1:0}", current, maximum);
            float fraction = maximum > 0 ? (float)current / maximum : 0;
            displayed = Mathf.MoveTowards(displayed, fraction, 2.6f * Time.unscaledDeltaTime);
            life.fillAmount = displayed;
            life.color = HealthColor(ui.Theme, fraction);
            for (int i = 0; i < energy.Length; i++) energy[i].fillAmount = Mathf.Clamp01(player.DodgeEnergy - i);
            float charge = player.UltimateCharge;
            ultimateFill.fillAmount = charge;
            ultimate.SetText("Definitiva {0:0}%", charge * 100f);
        }
    }

    internal sealed class PartyHealthHUD
    {
        private sealed class Slot
        {
            internal RectTransform Root;
            internal UnityEngine.UI.Image Face, Life;
            internal TextMeshProUGUI Name, State;
            internal float Displayed = 1;
        }
        private readonly Slot[] slots = new Slot[4];
        private readonly HudUI ui;
        private readonly RectTransform root;
        internal PartyHealthHUD(HudUI ui, Transform parent)
        {
            this.ui = ui;
            root = ui.Place(parent, "PartyHealthHUD", BC, -90, 48, 1038, 92);
            for (int i = 0; i < slots.Length; i++)
            {
                var rect = ui.Place(root, $"Party slot {i + 1}", BL, 0, 0, 250, 91, ui.Theme.partySlot);
                ui.Panel(rect, "Nameplate", TL, 61, -11, 188, 70);
                ui.Art(rect, "Role", TL, 88, -18, 15, 15, ui.Theme.abilities[4], ui.Theme.gold);
                var slot = new Slot { Root = rect,
                    Face = ui.Portrait(rect, TL, 0, 0, 85),
                    Name = ui.Text(rect, "Alias", TL, 107, -12, 131, 32, 17, bold: true),
                    Life = ui.Meter(rect, TL, 91, -45, 149, 22, ui.Theme.green),
                    State = ui.Text(rect, "Health/State", TL, 91, -45, 149, 22, 16, bold: true, align: TextAlignmentOptions.Center) };
                slot.Name.fontSizeMin = 13;
                slot.Name.fontSizeMax = 17;
                slot.Name.enableAutoSizing = true;
                slot.State.outlineColor = new Color32(8, 16, 34, 255);
                slot.State.outlineWidth = .2f;
                slots[i] = slot;
            }
        }

        internal void Refresh(RealmPlayer local)
        {
            int count = 0;
            if (RealmSession.InRoom)
                for (int i = 0; i < 5 && count < slots.Length; ++i)
                {
                    if (!RealmSession.TryGetActor(i, out var player) || player == local) continue;
                    var slot = slots[count++];
                    slot.Root.gameObject.SetActive(true);
                    slot.Face.sprite = ui.Theme.portraits[i];
                    var alias = RealmSession.Current.GameplayAlias(i);
                    Set(slot.Name, string.IsNullOrWhiteSpace(alias) ? player.HeroLabel : alias);
                    int max = player.MaximumHealth, hp = player.CurrentHealth;
                    float fraction = max > 0 ? (float)hp / max : 0;
                    slot.Displayed = Mathf.MoveTowards(slot.Displayed, fraction, 3f * Time.unscaledDeltaTime);
                    slot.Life.fillAmount = slot.Displayed;
                    slot.Life.color = HealthColor(ui.Theme, fraction);
                    if (player.Combat.IsDowned) Set(slot.State, "Abatido");
                    else if (hp <= 0) Set(slot.State, "Derrotado");
                    else slot.State.SetText("{0:0} / {1:0}", hp, max);
                }
            root.sizeDelta = new Vector2(Mathf.Max(1, count * 261 - 11), 92);
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].Root.anchoredPosition = new Vector2(i * 261, 0);
                if (i >= count) slots[i].Root.gameObject.SetActive(false);
            }
        }
    }
}
