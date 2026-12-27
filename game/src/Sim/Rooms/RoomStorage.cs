using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;

namespace Remoria.Sim.Rooms;

public class RoomStorage
{

    public Dictionary<ItemInfo, int> Allocation { get; } = new Dictionary<ItemInfo, int>();
    private readonly Dictionary<Vector2I, ItemStack> _contents = new Dictionary<Vector2I, ItemStack>();
    public IEnumerable<KeyValuePair<Vector2I, ItemStack>> Contents => _contents;

    public int Get(ItemInfo item)
    {
        Allocation.TryGetValue(item, out int crates);
        return crates;
    }

    public void Set(ItemInfo item, int crates, int crateCount)
    {
        int others = 0;
        foreach (KeyValuePair<ItemInfo, int> pair in Allocation)
        {
            if (pair.Key != item)
            {
                others += pair.Value;
            }

        }
        Allocation[item] = Mathf.Clamp(crates, 0, crateCount - others);
    }
    
    public ItemStack GetContents(Vector2I crate)
    {
        _contents.TryGetValue(crate, out ItemStack stack);
        return stack;
    }
    
    // Put items into a crate. Returns how many didn't fit.
    public int Deposit(Vector2I crate, ItemInfo item, int count, int capacity)
    {
        ItemStack existing = GetContents(crate);
        if (existing != null && existing.Info != item)
        {
            return count;
        }

        int stored = existing == null ? 0 : existing.Count;
        int added = Math.Min(count, capacity - stored);
        if (added <= 0)
        {
            return count;
        }

        if (existing == null)
        {
            _contents[crate] = new ItemStack(item, added);
        }
        else
        {
            existing.Count += added;
        }
        return count - added;
    }

    // Take items out of a crate.
    public ItemStack Withdraw(Vector2I crate, int count)
    {
        ItemStack existing = GetContents(crate);
        if (existing == null)
        {
            return null;
        }

        int taken = Math.Min(count, existing.Count);
        existing.Count -= taken;
        if (existing.Count == 0)
        {
            _contents.Remove(crate);
        }
        return new ItemStack(existing.Info, taken);
    }

    // everything in this warehouse, summed per item
    public Dictionary<ItemInfo, int> GetTotals()
    {
        Dictionary<ItemInfo, int> totals = new Dictionary<ItemInfo, int>();
        foreach (ItemStack stack in _contents.Values)
        {
            totals.TryGetValue(stack.Info, out int current);
            totals[stack.Info] = current + stack.Count;
        }
        return totals;
    }
    
    
    
}