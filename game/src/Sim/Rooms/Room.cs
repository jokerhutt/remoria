using Godot;

namespace Remoria.Sim.Rooms;

public class Room
{
    public RoomTypeInfo Type { get; }
    public Rect2I Area { get; }

    public Room(RoomTypeInfo type, Rect2I area)
    {
        Type = type;
        Area = area;
    }

    public Rect2I Interior => Area.Grow(-1); //1 tile space for walls

    public bool IsWall(Vector2I tile)
    {
        return Area.HasPoint(tile) && !Interior.HasPoint(tile);
    }

    public bool IsInside(Vector2I tile)
    {
        return Interior.HasPoint(tile);
    }



}