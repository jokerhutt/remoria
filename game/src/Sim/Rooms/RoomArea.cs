using Godot;

namespace Remoria.Sim.Rooms;

public class RoomArea
{
    public Rect2I Bounds { get; }

    public RoomArea(Rect2I bounds)
    {
        Bounds = bounds;
    }

    public Rect2I Interior => Bounds.Grow(-1);

    public bool IsWall(Vector2I tile)
    {
        return Bounds.HasPoint(tile) && !Interior.HasPoint(tile);
    }

    public bool IsInside(Vector2I tile)
    {
        return Interior.HasPoint(tile);
    } 
    
    public bool IsCorner(Vector2I tile)
    {
        bool edgeX = tile.X == Bounds.Position.X || tile.X == Bounds.End.X - 1;
        bool edgeY = tile.Y == Bounds.Position.Y || tile.Y == Bounds.End.Y - 1;
        return edgeX && edgeY;
    }
    
}