using System;
using System.Collections.Generic;
using Godot;

namespace Remoria.Sim.Items;

public class ItemGrid
{
    
    private readonly Dictionary<Vector2I, ItemStack> _items = new Dictionary<Vector2I, ItemStack>();
    public IEnumerable<KeyValuePair<Vector2I, ItemStack>> All => _items;
    public event Action Changed;

    public ItemStack Get(Vector2I tile)
    {
        _items.TryGetValue(tile, out ItemStack item);
        return item;
    }
    
    public int Add(ItemInfo info, int count, Vector2I tile)
    {
        ItemStack existing = Get(tile);

        if (existing == null)
        {
            int placed = Math.Min(count, info.StackSize);
            _items[tile] = new ItemStack(info, placed);
            Changed?.Invoke();
            return count - placed;
        }

        if (existing.Info != info)
        {
            return count;
        }

        int room = info.StackSize - existing.Count;
        int added = Math.Min(count, room);

        if (added > 0)
        {
            existing.Count += added;
            Changed?.Invoke();
        }

        return count - added;
    } 
    
    public List<Vector2I> GetLooseItemTiles()
    {
        return new List<Vector2I>(_items.Keys);
    }
    
    public Vector2I? FindNearest(ItemInfo info, Vector2I from)
    {
        Vector2I? best = null;
        float bestDistance = float.MaxValue;

        foreach (KeyValuePair<Vector2I, ItemStack> pair in _items)
        {
            if (pair.Value.Info != info)
            {
                continue;
            }

            float distance = ((Vector2)(pair.Key - from)).Length();
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = pair.Key;
            }
        }
        return best;
    }
    
    public Dictionary<ItemInfo, int> GetTotals()
    {
        Dictionary<ItemInfo, int> totals = new Dictionary<ItemInfo, int>();
        foreach (ItemStack stack in _items.Values)
        {
            totals.TryGetValue(stack.Info, out int current);
            totals[stack.Info] = current + stack.Count;
        }
        return totals;
    }

    public ItemStack Take(Vector2I tile, int count)
    {
        ItemStack existing = Get(tile);
        if (existing == null)
        {
            return null;
        }

        int taken = Math.Min(count, existing.Count);
        existing.Count -= taken;

        if (existing.Count == 0)
        {
            _items.Remove(tile);
        }

        Changed?.Invoke();
        return new ItemStack(existing.Info, taken);
    }
    
}