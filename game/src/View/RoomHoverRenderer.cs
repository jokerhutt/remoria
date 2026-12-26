using Remoria.Sim;
using Remoria.Sim.Rooms;

namespace Remoria.View;

using Godot;

public partial class RoomHoverRenderer : Node2D
{
    private static readonly Color Tint = new Color(1f, 1f, 1f, 0.12f);

    private World _world;
    private TileMapLayer _grid;
    private Room _hovered;

    public void Init(World world, TileMapLayer grid)
    {
        _world = world;
        _grid = grid;
    }

    public override void _Process(double delta)
    {
        if (_world == null)
        {
            return;
        }

        Vector2I tile = _grid.LocalToMap(_grid.GetLocalMousePosition());
        Room room = _world.Rooms.Get(tile);
        if (room != null && !room.Area.IsInside(tile))
        {
            room = null;
        }

        if (room != _hovered)
        {
            _hovered = room;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        if (_hovered == null)
        {
            return;
        }

        int size = ViewConstants.TileSize;
        Rect2I interior = _hovered.Area.Interior;
        DrawRect(new Rect2(interior.Position * size, interior.Size * size), Tint);
    }
}