using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Zones;

public class StorageService
{
    private readonly ItemGrid _items; // loose items
    private readonly StructureGrid _structures;
    private readonly RoomGrid _rooms;
    
    private readonly Dictionary<Vector2I, ItemStack> _contents = new Dictionary<Vector2I, ItemStack>(); // stored items
    
    public event Action Changed;
    
    public StorageService(ItemGrid items, StructureGrid structures, RoomGrid rooms) 
    {
        _items = items;
        _structures = structures;
        _rooms = rooms;
    }
    
    public ItemStack GetContents(Vector2I crate)
    {
        _contents.TryGetValue(crate, out ItemStack stack);
        return stack;
    }
    
    public IEnumerable<KeyValuePair<Vector2I, ItemStack>> AllContents => _contents;
    
    public int GetCapacity(Vector2I crate)
    {
        Structure structure = _structures.Get(crate);
        if (structure == null || structure.Info.Storage == null)
        {
            return 0;
        }
        return structure.Info.Storage.Capacity;
    }
    
    public int Deposit(Vector2I crate, ItemInfo item, int count)
    {
        ItemStack existing = GetContents(crate);
        if (existing != null && existing.Info != item)
        {
            return count;   // crate holds something else
        }

        int stored = existing == null ? 0 : existing.Count;
        int added = Math.Min(count, GetCapacity(crate) - stored);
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
        Changed?.Invoke();
        return count - added;
    }
    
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
        Changed?.Invoke();
        return new ItemStack(existing.Info, taken);
    }
    
    public Vector2I? FindStorageTile(ItemInfo info)
    {
        foreach (Room room in _rooms.All)
        {
            foreach (KeyValuePair<Vector2I, ItemInfo> crate in GetCrateAssignments(room))
            {
                if (crate.Value != info)
                {
                    continue;
                }

                ItemStack existing = GetContents(crate.Key);
                int stored = existing == null ? 0 : existing.Count;
                if (stored < GetCapacity(crate.Key))
                {
                    return crate.Key;
                }
            }
        }
        return null;
    }
    
    public void SetAllocation(Room room, ItemInfo item, int crates)
    {
        room.Storage.Set(item, crates, GetCrates(room).Count);
        Changed?.Invoke();
    }
    
    public List<Vector2I> GetCrates(Room room)
    {
        List<Vector2I> crates = new List<Vector2I>();
        Rect2I inside = room.Area.Interior;

        for (int y = inside.Position.Y; y < inside.End.Y; y++)
        {
            for (int x = inside.Position.X; x < inside.End.X; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                Structure structure = _structures.Get(tile);
                if (structure != null && structure.Info.Storage != null)
                {
                    crates.Add(tile);
                }
            }
        }
        return crates;
    }
    
    public Dictionary<Vector2I, ItemInfo> GetCrateAssignments(Room room)
    {
        Dictionary<Vector2I, ItemInfo> result = new Dictionary<Vector2I, ItemInfo>();
        if (room.Storage == null)
        {
            return result;
        }

        List<Vector2I> crates = GetCrates(room);
        int index = 0;

        foreach (KeyValuePair<ItemInfo, int> pair in room.Storage.Allocation)
        {
            for (int i = 0; i < pair.Value && index < crates.Count; i++)
            {
                result[crates[index]] = pair.Key;
                index++;
            }
        }
        return result;
    }
    
    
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
    
    public Vector2I? FindNearestContents(ItemInfo info, Vector2I from)
    {
        Vector2I? best = null;
        float bestDistance = float.MaxValue;

        foreach (KeyValuePair<Vector2I, ItemStack> pair in _contents)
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
    
}