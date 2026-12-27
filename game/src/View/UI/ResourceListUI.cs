using System.Collections.Generic;
using System.Text;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;

namespace Remoria.View.UI;

public partial class ResourceListUI : GridContainer
{
    private static readonly Color Dim = new Color(1f, 1f, 1f, 0.6f);
    private static readonly Color Over = new Color(0.9f, 0.3f, 0.25f);

    public void Render(World world)
    {
        foreach (Node child in GetChildren())
        {
            child.QueueFree();
        }

        Dictionary<ItemInfo, int> stored = world.StorageService.GetTotals();
        Dictionary<ItemInfo, int> loose = world.Items.GetTotals();
        Dictionary<ItemInfo, int> capacities = world.StorageService.GetCapacities();

        // header
        AddCell("Item", Dim);
        AddCell("Stored", Dim);
        AddCell("Loose", Dim);
        AddCell("Capacity", Dim);
        AddCell("Fill", Dim);

        foreach (ItemInfo item in ItemInfo.All)
        {
            stored.TryGetValue(item, out int storedCount);
            loose.TryGetValue(item, out int looseCount);
            capacities.TryGetValue(item, out int capacity);

            if (storedCount == 0 && looseCount == 0 && capacity == 0)
            {
                continue;   // nothing to show for this item
            }

            AddCell(item.Id, Colors.White);
            AddCell(storedCount.ToString(), Colors.White);
            AddCell(looseCount.ToString(), Colors.White);
            AddCell(capacity.ToString(), Colors.White);

            if (capacity == 0)
            {
                AddCell("no storage", Over);
            }
            else
            {
                int fill = Mathf.RoundToInt(100f * (storedCount + looseCount) / capacity);
                AddCell($"{fill}%", fill > 100 ? Over : Colors.White);
            }
        }
    }

    private void AddCell(string text, Color color)
    {
        Label label = new Label { Text = text, Modulate = color };
        AddChild(label);
    }
}