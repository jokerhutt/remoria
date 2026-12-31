using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Zones;

public class StorageService
{
    private readonly StructureGrid _structures;
    private readonly RoomGrid _rooms;
    
    public event Action Changed;
    
    public StorageService(StructureGrid structures, RoomGrid rooms) 
    {
        _structures = structures;
        _rooms = rooms;
    }
    
    private RoomStorage WarehouseOf(Vector2I crate)
    {
        Room room = _rooms.Get(crate);
        return room?.Storage;
    }
    
    public ItemStack GetCrateContents(Vector2I crate)
    {
        return WarehouseOf(crate)?.GetContents(crate);
    }

    public int GetCapacity(Vector2I crate)
    {
        Structure structure = _structures.Get(crate);
        if (structure == null || structure.Info.Storage == null)
        {
            return 0;
        }
        return structure.Info.Storage.Capacity;
    }
    
    public Dictionary<ItemInfo, int> GetCapacities()
    {
        Dictionary<ItemInfo, int> capacities = new Dictionary<ItemInfo, int>();
        foreach (Room room in _rooms.All)
        {
            foreach (KeyValuePair<Vector2I, ItemInfo> crate in GetCrateAssignments(room))
            {
                capacities.TryGetValue(crate.Value, out int current);
                capacities[crate.Value] = current + GetCapacity(crate.Key);
            }
        }
        return capacities;
    }

    // Returns how many didn't fit.
    public int PutInCrate(Vector2I crate, ItemInfo item, int count)
    {
        RoomStorage warehouse = WarehouseOf(crate);
        if (warehouse == null)
        {
            return count;
        }

        int left = warehouse.Deposit(crate, item, count, GetCapacity(crate));
        if (left != count)
        {
            Changed?.Invoke();
        }
        return left;
    }

    public ItemStack TakeFromCrate(Vector2I crate, int count)
    {
        RoomStorage warehouse = WarehouseOf(crate);
        if (warehouse == null)
        {
            return null;
        }

        ItemStack taken = warehouse.Withdraw(crate, count);
        if (taken != null)
        {
            Changed?.Invoke();
        }
        return taken;
    }

    // every crate's contents in every warehouse (for the renderer)
    public IEnumerable<KeyValuePair<Vector2I, ItemStack>> AllCrateContents
    {
        get
        {
            foreach (Room room in _rooms.All)
            {
                if (room.Storage == null)
                {
                    continue;
                }
                foreach (KeyValuePair<Vector2I, ItemStack> pair in room.Storage.Contents)
                {
                    yield return pair;
                }
            }
        }
    }

    // global totals = every warehouse's totals added up
    public Dictionary<ItemInfo, int> GetTotals()
    {
        Dictionary<ItemInfo, int> totals = new Dictionary<ItemInfo, int>();
        foreach (Room room in _rooms.All)
        {
            if (room.Storage == null)
            {
                continue;
            }
            foreach (KeyValuePair<ItemInfo, int> pair in room.Storage.GetTotals())
            {
                totals.TryGetValue(pair.Key, out int current);
                totals[pair.Key] = current + pair.Value;
            }
        }
        return totals;
    }

    public int GetFreeSpace(Vector2I crate)
    {
        ItemStack existing = GetCrateContents(crate);
        int stored = existing == null ? 0 : existing.Count;
        return GetCapacity(crate) - stored;
    }
    




    // --- crates and allocation ---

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
    
    public Vector2I? FindOutputCrate(Room room, ItemInfo item)
    {
        foreach (Vector2I crate in GetCrates(room))
        {
            ItemStack existing = GetCrateContents(crate);
            if (existing == null)
            {
                return crate;
            }
            if (existing.Info == item && existing.Count < GetCapacity(crate))
            {
                return crate;
            }
        }
        return null;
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

    // --- questions the jobs ask ---

    public Vector2I? FindStorageTile(ItemInfo info, ISet<Vector2I> skip = null)
    {
        
        foreach (Room room in _rooms.All)
        {
            
            if (!room.Type.IsWarehouse)
            {
                continue;
            }
            
            Vector2I? tile = FindStorageTile(info, room, skip);
            if (tile != null)
            {
                return tile;
            }
        }
        return null;
    }
    
    public Vector2I? FindStorageTile(ItemInfo info, Room room, ISet<Vector2I> skip = null)
    {
        foreach (KeyValuePair<Vector2I, ItemInfo> crate in GetCrateAssignments(room))
        {
            if (crate.Value != info || (skip != null && skip.Contains(crate.Key)))
            {
                continue;
            }
            if (GetFreeSpace(crate.Key) > 0)
            {
                return crate.Key;
            }
        }
        return null;
    }

    // closest crate holding this item
    public Vector2I? FindNearestContents(ItemInfo info, Vector2I from)
    {
        Vector2I? best = null;
        float bestDistance = float.MaxValue;

        foreach (KeyValuePair<Vector2I, ItemStack> pair in AllCrateContents)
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