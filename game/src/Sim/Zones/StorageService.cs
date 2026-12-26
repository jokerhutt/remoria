using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Zones;

public class StorageService
{
    private readonly ItemGrid _items;
    private readonly StructureGrid _structures;
    private readonly RoomGrid _rooms;
    
    public StorageService(ItemGrid items, StructureGrid structures, RoomGrid rooms) 
    {
        _items = items;
        _structures = structures;
        _rooms = rooms;
    }
    
    public List<Vector2I> GetLooseItemTiles()
    {
        List<Vector2I> loose = new List<Vector2I>();

        foreach (KeyValuePair<Vector2I, ItemStack> pair in _items.All)
        {
            if (!IsStored(pair.Key, pair.Value.Info))
            {
                loose.Add(pair.Key);
            }
        }
        return loose;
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

                ItemStack existing = _items.Get(crate.Key);
                int capacity = _structures.Get(crate.Key).Info.Storage.Capacity;

                if (existing == null || (existing.Info == info && existing.Count < capacity))
                {
                    return crate.Key;
                }
            }
        }
        return null;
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

        foreach (KeyValuePair<Vector2I, ItemStack> pair in _items.All)
        {
            if (!IsStored(pair.Key, pair.Value.Info))
            {
                continue;
            }

            totals.TryGetValue(pair.Value.Info, out int current);
            totals[pair.Value.Info] = current + pair.Value.Count;
        }
        return totals;
    }
    
    public bool IsStored(Vector2I tile, ItemInfo item)
    {
        Room room = _rooms.Get(tile);
        if (room == null)
        {
            return false;
        }

        GetCrateAssignments(room).TryGetValue(tile, out ItemInfo assigned);
        return assigned == item;
    }
    
}