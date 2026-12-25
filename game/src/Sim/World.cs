using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Items;
using Remoria.Sim.Pawns;
using Remoria.Sim.Structures;
using Remoria.Sim.Zones;

namespace Remoria.Sim; 

public class World
{
    public readonly int Width, Height;
    private readonly Terrain[] _terrain;
    private readonly Structure[] _structures;
    private readonly Dictionary<Vector2I, ItemStack> _items = new Dictionary<Vector2I, ItemStack>();
    public List<Stockpile> Stockpiles { get; } = new List<Stockpile>();
    private readonly HashSet<Vector2I> _harvestMarks = new HashSet<Vector2I>();
    public List<Pawn> Pawns { get; } = new List<Pawn>();

    private readonly Dictionary<Vector2I, Blueprint> _blueprints = new Dictionary<Vector2I, Blueprint>();

    public event Action ItemsChanged;
    public event Action<Vector2I> StructuresChanged;
    public event Action HarvestMarksChanged;
    public event Action BlueprintsChanged;
    
    public World(int width, int height)
    {
        Width = width; Height = height;
        _terrain = new Terrain[width * height];
        _structures = new Structure[width * height];
    }

    public Pawn SpawnPawn(Vector2I tile)
    {
        Pawn pawn = new Pawn(tile);
        Pawns.Add(pawn);
        return pawn;
    }
    
    public bool IsWalkable(Vector2I tile)
    {

        Structure structure = GetStructure(tile);

        if (structure != null && structure.Info.BlocksMovement)
        {
            return false;
        }
        
        Terrain terrain = GetTerrain(tile.X, tile.Y);
        
        //TODO update 
        return terrain == Terrain.Grass;
    }

    public float GetMoveCost(Vector2I tile)
    {
        Terrain terrain = GetTerrain(tile.X, tile.Y);

        switch (terrain)
        {
            case Terrain.Grass: return 1.5f;
            default: return 1.5f;
        }
        
    }

    public Terrain GetTerrain(int x, int y) => _terrain[y * Width + x];

    public Structure GetStructure(Vector2I tile)
    {
        return _structures[tile.Y * Width + tile.X];
    }
    
    public int DeliverToBlueprint(Vector2I tile, ItemInfo item, int count)
    {
        Blueprint blueprint = GetBlueprint(tile);
        if (blueprint == null)
        {
            return count;
        }
        int left = blueprint.Deliver(item, count);
        BlueprintsChanged?.Invoke();
        return left;
    }
    
    public void AddBlueprintWork(Vector2I tile, float seconds)
    {
        Blueprint blueprint = GetBlueprint(tile);
        if (blueprint == null)
        {
            return;
        }
        blueprint.AddWork(seconds);
        BlueprintsChanged?.Invoke();
    }
    
    
    public Vector2I? FindStandTile(Vector2I target)
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                Vector2I tile = target + new Vector2I(dx, dy);
                if (InBounds(tile) && IsWalkable(tile))
                {
                    return tile;
                }
            }
        }
        return null;
    }

    public ItemStack GetItem(Vector2I tile)
    {
        _items.TryGetValue(tile, out ItemStack item);
        return item;
    }

    public int AddItem(ItemInfo info, int count, Vector2I tile)
    {
        ItemStack existing = GetItem(tile);

        if (existing == null)
        {
            int placed = Math.Min(count, info.StackSize);
            _items[tile] = new ItemStack(info, count);
            ItemsChanged?.Invoke();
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
            ItemsChanged?.Invoke();
        }

        return count - added;
    }
    
    public Vector2I? FindItem(ItemInfo info)
    {
        foreach (KeyValuePair<Vector2I, ItemStack> pair in _items)
        {
            if (pair.Value.Info == info)
            {
                return pair.Key;
            }
        }
        return null;
    }

    public ItemStack TakeItem(Vector2I tile, int count)
    {
        ItemStack existing = GetItem(tile);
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

        ItemsChanged?.Invoke();
        return new ItemStack(existing.Info, taken);
    }

    public List<Vector2I> GetLooseItemTiles()
    {
        List<Vector2I> result = new List<Vector2I>();

        foreach (Vector2I tile in _items.Keys)
        {
            if (!IsInStockpile(tile))
            {
                result.Add(tile);
            }
        }
        return result;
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
    
    public void DropNearby(ItemStack stack, Vector2I center)
    {
        int left = stack.Count;
        
        for (int radius = 0; radius < Math.Max(Width, Height); radius++)
        {
            for (int y = center.Y - radius; y <= center.Y + radius; y++)
            {
                for (int x = center.X - radius; x <= center.X + radius; x++)
                {
                    Vector2I tile = new Vector2I(x, y);
                    if (!InBounds(tile))
                    {
                        continue;
                    }

                    left = AddItem(stack.Info, left, tile);
                    if (left == 0)
                    {
                        return;
                    }

                }
            }
        }
    }
    
    public bool InBounds(Vector2I tile)
    {
        return tile.X >= 0 && tile.Y >= 0 && tile.X < Width && tile.Y < Height;
    }
    
    public bool IsMarkedForHarvest(Vector2I tile)
    {
        return _harvestMarks.Contains(tile);
    }
    
    public Vector2I? FindStockpileTile(ItemInfo info)
    {
        foreach (Stockpile stockpile in Stockpiles)
        {
            foreach (Vector2I tile in stockpile.Tiles)
            {
                ItemStack existing = GetItem(tile);

                if (existing == null || (existing.Info == info && existing.Count < info.StackSize))
                {
                    return tile;
                }
            }
        }
        return null;   // no room anywhere
    }

    public void PlaceStructure(StructureInfo info, Vector2I tile)
    {
        _structures[tile.Y * Width + tile.X] = new Structure(info, tile);
        StructuresChanged?.Invoke(tile);
    }
    
    public void RemoveStructure(Vector2I tile)
    {
        _structures[tile.Y * Width + tile.X] = null;
        StructuresChanged?.Invoke(tile);
    }
    
    public Dictionary<ItemInfo, int> GetStockpileTotals()
    {
        Dictionary<ItemInfo, int> totals = new Dictionary<ItemInfo, int>();

        foreach (Stockpile stockpile in Stockpiles)
        {
            foreach (Vector2I tile in stockpile.Tiles)
            {
                ItemStack item = GetItem(tile);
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
    
    
    public void MarkForHarvest(Vector2I tile)
    {
        Structure structure = GetStructure(tile);
        if (structure != null && structure.Info.Kind == StructureKind.Plant)
        {
            _harvestMarks.Add(tile);
            HarvestMarksChanged?.Invoke();
        }
    }

    public void UnmarkHarvest(Vector2I tile)
    {
        _harvestMarks.Remove(tile);
        HarvestMarksChanged?.Invoke();
    }

    public IEnumerable<Vector2I> GetHarvestMarks()
    {
        return _harvestMarks;
    }

    public void PlaceBlueprint(StructureInfo info, Vector2I tile)
    {
        if (GetStructure(tile) != null || _blueprints.ContainsKey(tile))
        {
            return;
        }

        _blueprints[tile] = new Blueprint(info, tile);
        BlueprintsChanged?.Invoke();
    }

    public Blueprint GetBlueprint(Vector2I tile)
    {
        _blueprints.TryGetValue(tile, out Blueprint blueprint);
        return blueprint;
    }

    public void RemoveBlueprint(Vector2I tile)
    {
        if (_blueprints.Remove(tile))
        {
            BlueprintsChanged?.Invoke();
        }
    }
    
    public IEnumerable<Blueprint> GetBlueprints()
    {
        return _blueprints.Values;
    }

    public void CompleteBlueprint(Vector2I tile)
    {
        Blueprint blueprint = GetBlueprint(tile);
        if (blueprint == null)
        {
            return;
        }
        RemoveBlueprint(tile);
        PlaceStructure(blueprint.Info, tile);
    }
    
    
}