using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;

namespace Remoria.Sim.Zones;

public class StorageService
{
    private readonly ItemGrid _items;
    public List<Stockpile> Stockpiles { get; } = new List<Stockpile>();

    public StorageService(ItemGrid items)
    {
        _items = items;
    }
    
    public List<Vector2I> GetLooseItemTiles()
    {
        List<Vector2I> loose = new List<Vector2I>();

        foreach (KeyValuePair<Vector2I, ItemStack> pair in _items.All)
        {
            if (!IsInStockpile(pair.Key))
            {
                loose.Add(pair.Key);
            }
        }
        return loose;
    }
    
    public Vector2I? FindStockpileTile(ItemInfo info)
    {
        foreach (Stockpile stockpile in Stockpiles)
        {
            foreach (Vector2I tile in stockpile.Tiles)
            {
                ItemStack existing = _items.Get(tile);

                if (existing == null || (existing.Info == info && existing.Count < info.StackSize))
                {
                    return tile;
                }
            }
        }
        return null;
    }
    
    public bool IsInStockpile(Vector2I tile)
    {
        foreach (Stockpile stockpile in Stockpiles)
        {
            if (stockpile.Contains(tile))
            {
                return true;
            }
        }
        return false;
    }
    
    
    public Dictionary<ItemInfo, int> GetStockpileTotals()
    {
        Dictionary<ItemInfo, int> totals = new Dictionary<ItemInfo, int>();

        foreach (Stockpile stockpile in Stockpiles)
        {
            foreach (Vector2I tile in stockpile.Tiles)
            {
                ItemStack item = _items.Get(tile);
                if (item == null)
                {
                    continue;
                }

                totals.TryGetValue(item.Info, out int current);
                totals[item.Info] = current + item.Count;
            }
        }

        return totals;
    }
    
}