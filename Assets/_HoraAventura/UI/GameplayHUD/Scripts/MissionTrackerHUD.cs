using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static HoraAventura.HudUI;

namespace HoraAventura
{
    internal sealed class MissionTrackerHUD
    {
        private sealed class Row
        {
            internal RectTransform Root;
            internal TextMeshProUGUI Description, Count;
            internal UnityEngine.UI.Image Check;
        }
        private readonly HudUI ui;
        private readonly RectTransform root;
        private readonly TextMeshProUGUI title, summary, objectives;
        private readonly UnityEngine.UI.Image watermark;
        private readonly List<Row> rows = new();
        internal MissionTrackerHUD(HudUI ui, Transform parent)
        {
            this.ui = ui;
            root = ui.Panel(parent, "MissionTrackerHUD", TR, -23, -341, 427, 132);
            watermark = ui.Art(root, "Watermark", TR, -12, -11, 100, 88, ui.Theme.emblems[0], new Color(.58f,.74f,1,.12f));
            ui.Art(root, "Mission icon", TL, 25, -15, 38, 38, ui.Theme.markers[0], ui.Theme.gold);
            ui.Art(root, "Objective ornament", TL, 27, -197, 15, 15, ui.Theme.markers[2], ui.Theme.gold);
            ui.Text(root, "Header", TL, 74, -10, 290, 45, 24, "Misión activa", ui.Theme.gold, true);
            ui.Art(root, "Header rule", TL, 21, -56, 385, 1.5f, ui.Theme.solid, new Color(.72f,.56f,.28f,.65f));
            title = ui.Text(root, "Title", TL, 25, -62, 375, 36, 26, tint: ui.Theme.gold, bold: true);
            summary = ui.Text(root, "Summary", TL, 25, -105, 375, 80, 19, align: TextAlignmentOptions.TopLeft);
            summary.textWrappingMode = TextWrappingModes.Normal;
            objectives = ui.Text(root, "Objectives", TL, 48, -188, 375, 35, 20, "Objetivos", ui.Theme.gold, true);
        }

        internal void Refresh(QuestProgress quest, MinimapRealmConfig map)
        {
            watermark.sprite = ui.Theme.emblems[map.emblem];
            objectives.gameObject.SetActive(quest != null);
            title.gameObject.SetActive(quest != null);
            if (quest == null)
            {
                root.sizeDelta = new Vector2(427, 133);
                summary.rectTransform.anchoredPosition = new Vector2(25, -69);
                Set(summary, "Explora el reino o habla con un habitante para aceptar una misión.");
            }
            else
            {
                summary.rectTransform.anchoredPosition = new Vector2(25, -105);
                Set(title, quest.Title);
                Set(summary, quest.Summary);
            }
            int count = quest?.Objectives.Count ?? 0;
            for (int i = 0; i < count; ++i)
            {
                if (i == rows.Count) AddRow(i);
                var row = rows[i];
                row.Root.gameObject.SetActive(true);
                var objective = quest.Objectives[i];
                bool complete = objective.Current >= objective.Required;
                row.Check.sprite = ui.Theme.markers[complete ? 6 : 5];
                row.Check.color = complete ? ui.Theme.green : ui.Theme.gold;
                row.Description.color = complete ? ui.Theme.muted : ui.Theme.paper;
                Set(row.Description, objective.Description);
                row.Count.SetText("({0:0}/{1:0})", objective.Current, objective.Required);
            }
            if (quest != null)
            {
                int extra = quest.Status == QuestStatus.Ready ? 30 : 0;
                root.sizeDelta = new Vector2(427, 234 + count * 43 + extra);
                Set(objectives, extra > 0 ? (quest.DeliveryHint ?? "Entrega la misión") : "Objetivos");
            }
            for (int i = count; i < rows.Count; i++) rows[i].Root.gameObject.SetActive(false);
        }

        private void AddRow(int index)
        {
            var root = ui.Place(this.root, "Objective row", TL, 23, -224 - 43 * index, 380, 41, ui.Theme.objectiveRow);
            var check = ui.Art(root, "Progress", TL, 0, -8, 19, 19, ui.Theme.markers[5], ui.Theme.gold);
            var label = ui.Text(root, "Description", TL, 33, 0, 283, 41, 18);
            label.textWrappingMode = TextWrappingModes.Normal;
            var count = ui.Text(root, "Counter", TR, 0, 0, 60, 41, 18, align: TextAlignmentOptions.MidlineRight);
            rows.Add(new Row { Root = root, Description = label, Count = count, Check = check });
        }
    }
}
