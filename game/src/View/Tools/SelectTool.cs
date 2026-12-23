using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.View.Orders;

public class SelectTool : ITool
{

    private readonly World _world;
    private readonly Pathfinder _pathfinder;

    public SelectTool(World world, Pathfinder pathfinder)
    {
        _world = world;
        _pathfinder = pathfinder;
    }

    public void OnClick(Vector2I tile)
    {
        Pawn pawn = _world.Pawns[0];
        List<Vector2I> path = _pathfinder.FindPath(pawn.Tile, tile);
        pawn.SetPath(path);
    }

    public void OnDragEnd(Rect2I area)
    {
       // 
    }
}