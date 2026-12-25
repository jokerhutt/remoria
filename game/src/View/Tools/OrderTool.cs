using Godot;
using Remoria.Sim;
using Remoria.Sim.Pathfinding;

namespace Remoria.View.Orders;

public class OrderTool : ITool 
{

    private World _world;
    private readonly OrderMode _mode;

    public OrderTool(World world, OrderMode mode)
    {
        _world = world;
        _mode = mode;
    }

    public void OnClick(Vector2I tile)
    {
        OnDragEnd(new Rect2I(tile, Vector2I.One));
    }

    public void OnDragEnd(Rect2I area)
    {
        for (int y = area.Position.Y; y < area.End.Y; y++)
        {
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                if (!_world.InBounds(tile))
                {
                    continue;
                }

                if (_mode == OrderMode.Chop)
                {
                    _world.Designations.MarkHarvest(tile);
                    GD.Print($"Created chop order for ({tile.X}, {tile.Y})");
                }

                if (_mode == OrderMode.Cancel)
                {
                    _world.Designations.MarkHarvest(tile);
                    GD.Print($"Cancelled chop order for ({tile.X}, {tile.Y})");
                }
                
            }
        }
    }
}