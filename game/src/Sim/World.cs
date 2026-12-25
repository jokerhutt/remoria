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
    public int Width { get; }
    public int Height { get; }
    
    public ItemGrid Items { get; }
    public StructureGrid Structures { get; }
    public BlueprintGrid Blueprints { get; }
    
    private readonly Terrain[] _terrain;
    public List<Stockpile> Stockpiles { get; } = new List<Stockpile>();
    private readonly HashSet<Vector2I> _harvestMarks = new HashSet<Vector2I>();
    public List<Pawn> Pawns { get; } = new List<Pawn>();

    private readonly Dictionary<Vector2I, Blueprint> _blueprints = new Dictionary<Vector2I, Blueprint>();

    public event Action HarvestMarksChanged;
    
    public World(int width, int height)
    {
        Width = width; Height = height;
        _terrain = new Terrain[width * height];

        Items = new ItemGrid();
        Structures = new StructureGrid(Width, Height);

    }

    public Pawn SpawnPawn(Vector2I tile)
    {
        Pawn pawn = new Pawn(tile);
        Pawns.Add(pawn);
        return pawn;
    }
    
    public bool CanBuild(Vector2I tile)
    {
        return InBounds(tile)
               && Structures.Get(tile) == null
               && Blueprints.Get(tile) == null;
    }
    
    public void PlaceBlueprint(StructureInfo info, Vector2I tile)
    {
        if (CanBuild(tile))
        {
            Blueprints.Place(info, tile);
        }
    }
    
    public void CompleteBlueprint(Vector2I tile)
    {
        Blueprint blueprint = Blueprints.Get(tile);
        if (blueprint == null)
        {
            return;
        }

        Blueprints.Remove(tile);
        Structures.Place(blueprint.Info, tile);
    }
    
    public bool IsWalkable(Vector2I tile)
    {

        Structure structure = Structures.Get(tile);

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

    public List<Vector2I> GetLooseItemTiles()
    {
        List<Vector2I> result = new List<Vector2I>();

        foreach (Vector2I tile in Items._items.Keys)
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

                    left = Items.Add(stack.Info, left, tile);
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
                ItemStack existing = Items.Get(tile);

                if (existing == null || (existing.Info == info && existing.Count < info.StackSize))
                {
                    return tile;
                }
            }
        }
        return null;   // no room anywhere
    }


    
    public Dictionary<ItemInfo, int> GetStockpileTotals()
    {
        Dictionary<ItemInfo, int> totals = new Dictionary<ItemInfo, int>();

        foreach (Stockpile stockpile in Stockpiles)
        {
            foreach (Vector2I tile in stockpile.Tiles)
            {
                ItemStack item = Items.Get(tile);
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
        Structure structure = Structures.Get(tile);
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


    
    
}