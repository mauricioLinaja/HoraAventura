using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static HoraAventura.HudUI;

namespace HoraAventura
{
    internal sealed class HudBindings
    {
        internal static readonly string[] Commands = { "Basic", "Special", "Ability", "Ultimate", "Interact", "Heal" };
        internal readonly string[] Labels = new string[Commands.Length];
        private InputActionAsset previous;
        private bool wasGamepad;
        internal bool Refresh(InputActionAsset asset)
        {
            bool gamepad = Gamepad.current is { } pad && pad.lastUpdateTime >
                Mathf.Max((float)(Keyboard.current?.lastUpdateTime ?? 0), (float)(Mouse.current?.lastUpdateTime ?? 0));
            if (!asset || (previous == asset && gamepad == wasGamepad)) return false;
            previous = asset;
            wasGamepad = gamepad;
            for (int i = 0; i < Commands.Length; ++i)
            {
                var action = asset.FindAction(Commands[i]);
                Labels[i] = "";
                for (int j = 0; j < action.bindings.Count; j++)
                {
                    string path = action.bindings[j].effectivePath;
                    if (string.IsNullOrEmpty(path) || path.StartsWith("<Gamepad>") != gamepad) continue;
                    Labels[i] = path switch
                    {
                        "<Mouse>/leftButton" => "Clic izq.",
                        "<Mouse>/rightButton" => "Clic der.",
                        "<Gamepad>/buttonSouth" => "A",
                        "<Gamepad>/buttonWest" => "X",
                        "<Gamepad>/buttonEast" => "B",
                        "<Gamepad>/buttonNorth" => "Y",
                        _ => action.GetBindingDisplayString(j)
                    };
                    break;
                }
            }
            return true;
        }
    }

    internal sealed class AbilityBarHUD
    {
        private readonly HudUI ui;
        private readonly RectTransform root;
        private readonly UnityEngine.UI.Image[] sweep = new UnityEngine.UI.Image[4];
        private readonly UnityEngine.UI.Image crown;
        private readonly TextMeshProUGUI[] keys = new TextMeshProUGUI[4], time = new TextMeshProUGUI[4];
        private readonly float[] durations = new float[4];
        private int currentHero = -1;
        private bool hasBattery;

        internal AbilityBarHUD(HudUI ui, Transform parent)
        {
            this.ui = ui;
            root = ui.Place(parent, "AbilityBarHUD", BR, -28, 45, 437, 137);
            ui.Art(root, "Gold filigree", BL, -38, 13, 22, 94, ui.Theme.ornament, ui.Theme.gold);
            for (int i = 0; i < keys.Length; ++i)
            {
                float size = i == 3 ? 102 : 91;
                var slot = ui.Place(root, $"Ability slot {i + 1}", BL, 109 * i, 31, size, size, ui.Theme.abilitySlot);
                ui.Art(slot, ui.Theme.disc, Color.white);
                var iconColor = i == 3 ? ui.Theme.gold : (Color)new Color32(208, 247, 255, 255);
                ui.Art(slot, "Ability icon", C, 0, 0, size * .67f, size * .67f, ui.Theme.abilities[i], iconColor);
                var overlay = ui.Art(slot, "Cooldown sweep", C, 0, 0, size - 9, size - 9, ui.Theme.mask, new Color(.025f,.055f,.14f,.85f));
                overlay.type = UnityEngine.UI.Image.Type.Filled;
                overlay.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
                overlay.fillClockwise = false;
                overlay.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
                sweep[i] = overlay;
                var ring = ui.Art(slot, "Medallion rim", C, 0, 0, size, size, ui.Theme.ring,
                    i == 3 ? Color.white : (Color)new Color32(165, 239, 255, 255));
                if (i == 3) crown = ring;
                time[i] = ui.Text(slot, "Cooldown seconds", C, 0, 0, 70, 39, 25, tint: ui.Theme.paper, bold: true, align: TextAlignmentOptions.Center);
                var cap = ui.Panel(root, "Keycap", BL, 109 * i + (size - 96) / 2, -5, 96, 35, ui.Theme.bar);
                keys[i] = ui.Text(cap, "Binding", C, 0, 0, 80, 34, 16, bold: true, align: TextAlignmentOptions.Center);
            }
        }

        internal void Bind(HudBindings input)
        {
            for (int i = 0; i < keys.Length; ++i) Set(keys[i], input.Labels[i]);
        }

        internal void Refresh(RealmPlayer player)
        {
            bool battery = player.Progress.Has(OooRelic.TurboBattery);
            if (currentHero != player.CharacterIndex || hasBattery != battery)
            {
                currentHero = player.CharacterIndex;
                hasBattery = battery;
                for (int i = 0; i < durations.Length; ++i) durations[i] = player.Combat.CooldownDuration((CombatCommand)i);
            }
            for (int i = 0; i < sweep.Length; ++i)
            {
                float remain = player.HudCooldown((CombatCommand)i);
                sweep[i].fillAmount = remain / durations[i];
                time[i].gameObject.SetActive(remain > .07f);
                if (remain > .07f) time[i].SetText("{0:0}", Mathf.Ceil(remain));
            }
            if (sweep[3].fillAmount <= .001f)
            {
                float shine = .81f + .19f * Mathf.Sin(Time.unscaledTime * 3f);
                crown.color = new Color(1f, .96f, shine, 1f);
            }
            else crown.color = new Color32(195, 170, 128, 255);
        }
    }

    internal sealed class ControlsHintHUD
    {
        private readonly RectTransform root;
        private readonly TextMeshProUGUI[] keys = new TextMeshProUGUI[5];
        internal bool Visible => root.gameObject.activeSelf;
        internal ControlsHintHUD(HudUI ui, Transform parent)
        {
            root = ui.Place(parent, "ControlsHintHUD", BL, 26, 34, 244, 179);
            ui.Art(root, "Filigree", TL, 0, -5, 18, 164, ui.Theme.ornament, ui.Theme.gold);
            string[] names = { "Ataque", "Especial", "Habilidad", "Definitiva", "Interactuar" };
            for (int i = 0; i < names.Length; i++)
            {
                var chip = ui.Panel(root, "Key", TL, 30, -i * 34, 96, 29, ui.Theme.bar);
                keys[i] = ui.Text(chip, "Binding", C, 0, 0, 80, 27, 16, bold: true, align: TextAlignmentOptions.Center);
                var label = ui.Text(root, "Action", TL, 136, -i * 34, 128, 28, 19, names[i], bold: true);
                label.outlineWidth = .15f;
            }
        }
        internal void Toggle() => root.gameObject.SetActive(!Visible);
        internal void Bind(HudBindings input)
        {
            for (int i = 0; i < keys.Length; ++i) Set(keys[i], input.Labels[i]);
        }
    }

    internal sealed class InteractionPromptHUD
    {
        private readonly RectTransform hint, dialogue, encounter, menu;
        private readonly TextMeshProUGUI interact, hintKey, charges, speaker, speech, continuation, bossName, bossState, room;
        private readonly UnityEngine.UI.Image bossHealth;
        private readonly UnityEngine.UI.Button copy, leave;
        private string binding = "";
        internal bool MenuOpen => menu.gameObject.activeSelf;

        internal InteractionPromptHUD(HudUI ui, Transform parent, Transform modal, System.Action close, System.Action hints)
        {
            var edge = ui.Place(parent, "InteractionPromptHUD", BR, -26, 177, 526, 50);
            hint = ui.Panel(edge, "Interaction", BR, -120, 0, 406, 50, ui.Theme.ribbon);
            hintKey = ui.Text(hint, "Key", TL, 16, -5, 42, 42, 19, bold: true, align: TextAlignmentOptions.Center);
            ui.Art(hint, "Hand icon", TL, 63, -10, 30, 29, ui.Theme.abilities[6], ui.Theme.gold);
            interact = ui.Text(hint, "Description", TL, 104, -4, 287, 43, 19, bold: true);
            var supplies = ui.Panel(edge, "Healing supplies", BR, 0, 0, 105, 50, ui.Theme.ribbon);
            ui.Art(supplies, "Potion", TL, 13, -6, 33, 36, ui.Theme.abilities[5], ui.Theme.cyan);
            charges = ui.Text(supplies, "Healing charges", TR, -12, -6, 44, 38, 23, bold: true, align: TextAlignmentOptions.Center);

            dialogue = ui.Panel(parent, "Dialogue", BC, 0, 161, 632, 136);
            speaker = ui.Text(dialogue, "Speaker", TL, 23, -8, 545, 33, 23, tint: ui.Theme.gold, bold: true);
            speech = ui.Text(dialogue, "Speech", TL, 23, -43, 585, 58, 20, align: TextAlignmentOptions.TopLeft);
            speech.textWrappingMode = TextWrappingModes.Normal;
            continuation = ui.Text(dialogue, "Continue", TR, -22, -100, 420, 29, 17, tint: ui.Theme.gold,
                align: TextAlignmentOptions.MidlineRight);

            encounter = ui.Panel(parent, "Encounter", TC, 0, -82, 465, 79, ui.Theme.ribbon);
            bossName = ui.Text(encounter, "Boss", TC, 0, -3, 400, 32, 22, tint: ui.Theme.gold, bold: true, align: TextAlignmentOptions.Center);
            bossHealth = ui.Meter(encounter, TC, 0, -36, 370, 10, ui.Theme.danger);
            bossState = ui.Text(encounter, "Phase", TC, 0, -47, 415, 26, 17, align: TextAlignmentOptions.Center);

            menu = ui.Panel(modal, "Room menu", C, 0, 0, 495, 324);
            ui.Text(menu, "Title", TL, 32, -20, 405, 51, 32, "Menú de partida", ui.Theme.gold, true);
            room = ui.Text(menu, "Session status", TL, 35, -78, 425, 36, 22);
            copy = ui.Button(menu, "Copiar código de sala", TL, 34, -121, 427, 39,
                () => GUIUtility.systemCopyBuffer = RealmSession.Current.RoomCode);
            leave = ui.Button(menu, "Salir de la sala", TL, 34, -168, 427, 39,
                () => { if (RealmSession.Current) _ = RealmSession.Current.Leave(); });
            ui.Button(menu, "Mostrar u ocultar controles", TL, 34, -215, 427, 39, () => hints());
            ui.Button(menu, "Volver al juego", TL, 34, -262, 427, 39, () => close());
            menu.gameObject.SetActive(false);
        }

        internal void OpenMenu()
        {
            bool online = RealmSession.InRoom;
            menu.gameObject.SetActive(true);
            copy.gameObject.SetActive(online && RealmSession.Current.IsHost && !string.IsNullOrEmpty(RealmSession.Current.RoomCode));
            leave.gameObject.SetActive(online);
            Set(room, online ? (RealmSession.Current.IsHost ? "Host" : "Cliente") + "  /  " +
                RealmSession.Current.PlayerCount + " jugadores" : "Partida local");
        }

        internal void CloseMenu() => menu.gameObject.SetActive(false);
        internal void Bind(HudBindings input)
        {
            binding = input.Labels[4];
            Set(hintKey, binding);
        }

        internal void Refresh(RealmPlayer player, DialogueFrame line, RealmNpc boss, bool mapOpen)
        {
            var label = player.InteractionHint;
            hint.gameObject.SetActive(!string.IsNullOrEmpty(label) && line == null);
            Set(interact, label);
            charges.SetText("x{0:0}", player.HealingCharges);
            dialogue.gameObject.SetActive(line != null);
            if (line != null)
            {
                Set(speaker, line.speaker);
                Set(speech, line.line);
                if (string.IsNullOrEmpty(line.prompt)) Set(continuation, "");
                else if (continuation.text.Length < line.prompt.Length || !continuation.text.EndsWith(line.prompt, System.StringComparison.Ordinal)
                    || !continuation.text.StartsWith(binding, System.StringComparison.Ordinal))
                    Set(continuation, binding + "  " + line.prompt);
            }

            var final = FinalBattle.Current;
            string stage = final ? final.HudStage : null;
            var target = boss ? boss.HudEncounter : null;
            encounter.gameObject.SetActive(!mapOpen && (stage != null || target));
            if (mapOpen || (stage == null && !target)) return;
            Set(bossName, stage ?? boss.HudName);
            bossHealth.transform.parent.gameObject.SetActive(target);
            if (target)
            {
                bossHealth.fillAmount = target.Health.Maximum > 0 ? (float)target.Health.Current / target.Health.Maximum : 0;
                bossState.SetText("Fase {0:0}    {1:0} / {2:0}", target.Boss.Phase, target.Health.Current, target.Health.Maximum);
            }
            else bossState.SetText("Aliados reunidos  {0:0}", final.AllyCount);
        }
    }
}
