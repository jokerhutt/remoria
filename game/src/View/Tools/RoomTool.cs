using System;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Floors;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.View.Orders;

public enum RoomBrush
{
    None,
    Door,
    Furniture
}

public class RoomTool : ITool
{
    private readonly World _world;
    private readonly RoomTypeInfo _type;
    
    public RoomPlan Plan { get; private set; }
    public RoomBrush Brush { get; private set; } = RoomBrush.None;
    public StructureInfo SelectedFurniture { get; private set; }

    public event Action PlanChanged;
    public event Action Finished;

    public RoomTool(World world, RoomTypeInfo type)
    {
        _world = world;
        _type = type;
    }

    public void OnDragEnd(Rect2I area)
    {
        if (Plan == null)
        {
            if (area.Size.X >= 3 && area.Size.Y >= 3)
            {
                Plan = new RoomPlan(_type, new RoomArea(area));
                PlanChanged?.Invoke();
            }
            return;
        }

        for (int y = area.Position.Y; y < area.End.Y; y++)
        {
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                Paint(new Vector2I(x, y));
            }
        }
        PlanChanged?.Invoke();
    }

    public void OnClick(Vector2I tile)
    {
        if (Plan == null)
        {
            return;
        }

        Paint(tile);
        PlanChanged?.Invoke();
    }

    private void Paint(Vector2I tile)
    {
        if (Brush == RoomBrush.Door)
        {
            if (!Plan.Area.IsWall(tile) || Plan.Area.IsCorner(tile))
            {
                return;
            }
            if (!Plan.Doors.Remove(tile))
            {
                Plan.Doors.Add(tile);
            }
        }
        else if (Brush == RoomBrush.Furniture)
        {
            Vector2I? existing = Plan.FurnitureOriginAt(tile);
            if (existing != null)
            {
                Plan.Furniture.Remove(existing.Value);   // click on furniture = remove it
                return;
            }
            if (!_type.Allows(SelectedFurniture))
            {
                return;
            }
            foreach (StructurePart part in SelectedFurniture.Parts)
            {
                Vector2I partTile = tile + part.Offset;
                if (!Plan.Area.IsInside(partTile) || Plan.FurnitureOriginAt(partTile) != null)
                {
                    return; 
                }
            }
            Plan.Furniture[tile] = SelectedFurniture;
        }
    }
    
    public void SelectDoor()
    {
        Brush = RoomBrush.Door;
    }

    public void SelectFloor(FloorInfo floor)
    {
        if (Plan == null)
        {
            return;
        }

        Plan.Floor = floor;
        PlanChanged?.Invoke();

    }

    public void SelectFurniture(StructureInfo furniture)
    {
        Brush = RoomBrush.Furniture;
        SelectedFurniture = furniture;
    }

    public void Resize(Vector2I delta)
    {
        Plan?.Resize(delta);
        PlanChanged?.Invoke();
    }

    public void Construct()
    {
        if (Plan == null || !Plan.CanConstruct)
        {
            return;
        }
        _world.ConstructRoom(Plan, StructureInfo.Get("stone_wall"), StructureInfo.Get("wooden_door"));
        Plan = null;
        PlanChanged?.Invoke();
        Finished?.Invoke();
    }

    public void Cancel()
    {
        Plan = null;
        PlanChanged?.Invoke();
    }

    public void Exit()
    {
        Cancel();
    }
    
    


}