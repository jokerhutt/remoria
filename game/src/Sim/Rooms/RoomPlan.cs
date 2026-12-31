using System.Collections.Generic;
using Godot;
using Remoria.Sim.Floors;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Rooms;

public class RoomPlan
{
    public RoomTypeInfo Type { get; }
    public RoomArea Area { get; private set; }
    public HashSet<Vector2I> Doors { get; } = new HashSet<Vector2I>();
    public FloorInfo Floor { get; set; }
    public Dictionary<Vector2I, StructureInfo> Furniture { get; } = new Dictionary<Vector2I, StructureInfo>();
    
    public bool CanConstruct => Problem() == null;

    public RoomPlan(RoomTypeInfo type, RoomArea area)
    {
        Type = type;
        Area = area;
    }
    
    public void Resize(Vector2I delta)
    {
        Vector2I size = Area.Bounds.Size + delta;
        size = new Vector2I(Mathf.Max(3, size.X), Mathf.Max(3, size.Y));
        Area = new RoomArea(new Rect2I(Area.Bounds.Position, size));

        Doors.RemoveWhere(tile => !Area.IsWall(tile) || Area.IsCorner(tile));

        List<Vector2I> outside = new List<Vector2I>();
        foreach (KeyValuePair<Vector2I, StructureInfo> pair in Furniture)
        {
            foreach (StructurePart part in pair.Value.Parts)
            {
                if (!Area.IsInside(pair.Key + part.Offset))
                {
                    outside.Add(pair.Key);
                    break;
                }
            }
        }
        
        foreach (Vector2I tile in outside)
        {
            Furniture.Remove(tile);
        }
    }
    
    public string Problem()
    {
        if (Doors.Count == 0)
        {
            return "Needs a door";
        }
        return null;
    }
    
    public Vector2I? FurnitureOriginAt(Vector2I tile)
    {
        foreach (KeyValuePair<Vector2I, StructureInfo> pair in Furniture)
        {
            foreach (StructurePart part in pair.Value.Parts)
            {
                if (pair.Key + part.Offset == tile)
                {
                    return pair.Key;
                }
            }
        }
        return null;
    }
    
}