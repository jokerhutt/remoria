using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Floors;
using Remoria.Sim.Items;
using Remoria.Sim.Orders;
using Remoria.Sim.Pawns;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;
using Remoria.Sim.Zones;

namespace Remoria.Sim; 

public class World
{
    public int Width { get; }
    public int Height { get; }
    
    // Grids
    public ItemGrid Items { get; }
    public FloorGrid Floors { get; }
    public StructureGrid Structures { get; }
    public BlueprintGrid Blueprints { get; }
    public DesignationGrid Designations { get; }
    public RoomGrid Rooms { get; }
    
    // Services
    
    public StorageService StorageService { get; }
    public WorkforceService WorkforceService { get; }

    public GameClock Clock { get; } = new GameClock();

    private readonly Terrain[] _terrain;
    private readonly HashSet<Vector2I> _harvestMarks = new HashSet<Vector2I>();
    public List<Pawn> Pawns { get; } = new List<Pawn>();

    public World(int width, int height)
    {
        Width = width; Height = height;
        _terrain = new Terrain[width * height];

        // grid dbs
        Items = new ItemGrid();
        Floors = new FloorGrid(Width, Height);
        Structures = new StructureGrid(Width, Height);
        Blueprints = new BlueprintGrid();
        Designations = new DesignationGrid(Structures);
        Rooms = new RoomGrid();
        
        // services
        StorageService = new StorageService(Structures, Rooms);
        WorkforceService = new WorkforceService(Structures, Pawns);

    }

    public Pawn SpawnPawn(Vector2I tile)
    {
        Pawn pawn = new Pawn(tile);
        Pawns.Add(pawn);
        return pawn;
    }
    
    public bool CanBuild(IBuildable info, Vector2I tile)
    {
        if (!InBounds(tile) || Blueprints.Get(tile, info.Layer) != null)
        {
            return false;
        }
        if (info.Layer == BuildLayer.Floor)
        {
            return Floors.Get(tile) == null;
        }
        if (info is StructureInfo structure)
        {
            foreach (StructurePart part in structure.Parts)
            {
                Vector2I partTile = tile + part.Offset;
                if (!InBounds(partTile) || Structures.Get(partTile) != null)
                {
                    return false;
                }
            }
            return true;
        }
        return Structures.Get(tile) == null;
    }
    
    public void PlaceBlueprint(IBuildable info, Vector2I tile)
    {
        if (CanBuild(info, tile))
        {
            Blueprints.Place(info, tile);
        }
    }

    public void ConstructRoom(RoomPlan plan, StructureInfo wall, StructureInfo door)
    {
        Rooms.Add(new Room(plan.Type, plan.Area));

        Rect2I bounds = plan.Area.Bounds;
        for (int y = bounds.Position.Y; y < bounds.End.Y; y++)
        {
            for (int x = bounds.Position.X; x < bounds.End.X; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                
                if (plan.Floor != null && (plan.Area.IsInside(tile) || plan.Doors.Contains(tile)))
                {
                    PlaceBlueprint(plan.Floor, tile);
                }

                if (plan.Doors.Contains(tile))
                {
                    PlaceBlueprint(door, tile);
                }
                else if (plan.Area.IsWall(tile))
                {
                    PlaceBlueprint(wall, tile);
                }
                else if (plan.Furniture.TryGetValue(tile, out StructureInfo furniture))
                {
                    PlaceBlueprint(furniture, tile);
                }
            }
        }
    }
    
    public List<Vector2I> GetStations(Room room)
    {
        List<Vector2I> stations = new List<Vector2I>();
        if (room.Type.Craft == null)
        {
            return stations;
        }

        Rect2I inside = room.Area.Interior;
        for (int y = inside.Position.Y; y < inside.End.Y; y++)
        {
            for (int x = inside.Position.X; x < inside.End.X; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                Structure structure = Structures.Get(tile);
                if (structure != null && structure.Info == room.Type.Craft.Station)
                {
                    stations.Add(tile);
                }
            }
        }

        return stations;

    }
    
    public void SetAllocation(Room room, ItemInfo item, int crates)
    {
        StorageService.SetAllocation(room, item, crates);
        EjectUnassigned(room);
    }
    
    private void EjectUnassigned(Room room)
    {
        Dictionary<Vector2I, ItemInfo> assignments = StorageService.GetCrateAssignments(room);

        foreach (Vector2I crate in StorageService.GetCrates(room))
        {
            ItemStack stack = StorageService.GetCrateContents(crate);
            if (stack == null)
            {
                continue;
            }

            assignments.TryGetValue(crate, out ItemInfo assigned);
            if (assigned != stack.Info)
            {
                DropNearby(StorageService.TakeFromCrate(crate, stack.Count), crate);
            }
        }
    }
    
    public void CompleteBlueprint(Vector2I tile, BuildLayer layer)
    {
        Blueprint blueprint = Blueprints.Get(tile, layer);
        if (blueprint == null)
        {
            return;
        }

        Blueprints.Remove(tile, layer);
        if (blueprint.Info is FloorInfo floor)
        {
            Floors.Place(floor, tile);
        }
        else if (blueprint.Info is StructureInfo structure)
        {
            Structures.Place(structure, tile);
        }
    }
    
    public bool IsWalkable(Vector2I tile)
    {

        Structure structure = Structures.Get(tile);

        if (structure != null && structure.Info.BlocksMovement)
        {
            StructurePart part = structure.PartAt(tile);
            if (part == null || part.Role != PartRole.Dropoff)
            {
                return false;
            }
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
    
    public Vector2I? FindNearestSource(ItemInfo info, Vector2I from, out bool inCrate)
    {
        Vector2I? ground = Items.FindNearest(info, from);
        Vector2I? crate = StorageService.FindNearestContents(info, from);

        inCrate = false;
        if (ground == null)
        {
            inCrate = crate != null;
            return crate;
        }
        if (crate == null)
        {
            return ground;
        }

        float groundDistance = ((Vector2)(ground.Value - from)).Length();
        float crateDistance = ((Vector2)(crate.Value - from)).Length();
        inCrate = crateDistance < groundDistance;
        return inCrate ? crate : ground;
    }
    
    public ItemStack TakeFromSource(Vector2I tile, bool inCrate, ItemInfo info, int count)
    {
        ItemStack stack = inCrate ? StorageService.GetCrateContents(tile) : Items.Get(tile);
        if (stack == null || stack.Info != info)
        {
            return null;   // it's gone or changed
        }
        return inCrate ? StorageService.TakeFromCrate(tile, count) : Items.Take(tile, count);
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
                    if (!InBounds(tile) || !IsWalkable(tile))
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
    



    
    
}