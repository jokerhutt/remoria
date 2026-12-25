using System.Collections.Generic;
using System.Text;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;

namespace Remoria.View;

public partial class ResourceListUI : Label
{
    public void Render(World world)
    {
        Dictionary<ItemInfo, int> totals = world.StorageService.GetStockpileTotals();
        StringBuilder sb = new StringBuilder();

        foreach (KeyValuePair<ItemInfo, int> entry in totals)
        {
            sb.AppendLine($"{entry.Key.Id}: {entry.Value}");
        }

        Text = sb.Length > 0 ? sb.ToString() : "(stockpiles empty)";

    }

}