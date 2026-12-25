using System.Collections.Generic;
using Godot;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Rooms;

public class RoomPlan
{
    public RoomTypeInfo Type { get; }
    public RoomArea Area { get; }
    public HashSet<Vector2I> Doors { get; } = new HashSet<Vector2I>();
    public Dictionary<Vector2I, StructureInfo> Furniture { get; } = new Dictionary<Vector2I, StructureInfo>();

    public RoomPlan(RoomTypeInfo type, RoomArea area)
    {
        Type = type;
        Area = area;
    }
}