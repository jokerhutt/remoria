using System.Collections.Generic;
using Godot;
namespace Remoria.Sim.Pathfinding;

public class Pathfinder
{

    private readonly World _world;
    private readonly AStarGrid2D _grid = new AStarGrid2D();

    public Pathfinder(World world)
    {
        _world = world;
        _world.Structures.Changed += RefreshTile;

        _grid.Region = new Rect2I(0, 0, world.Width, world.Height);
        _grid.CellSize = Vector2.One;
        _grid.DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles;
        _grid.DefaultComputeHeuristic = AStarGrid2D.Heuristic.Octile;
        _grid.DefaultEstimateHeuristic = AStarGrid2D.Heuristic.Octile;
        _grid.Update();

        for (int y = 0; y < world.Height; y++)
        {
            for (int x = 0; x < world.Width; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                
                // set collidable
                _grid.SetPointSolid(tile, !world.IsWalkable(tile));
                
                // set move costs
                _grid.SetPointWeightScale(tile, world.GetMoveCost(tile));
            }
        }
    }

    public void RefreshTile(Vector2I tile)
    {
        _grid.SetPointSolid(tile, !_world.IsWalkable(tile));
    }

    public List<Vector2I> FindPath(Vector2I from, Vector2I to)
    {
        List<Vector2I> result = new List<Vector2I>();
        if (!_grid.IsInBoundsv(from) || !_grid.IsInBoundsv(to) || _grid.IsPointSolid(to))
        {
            return result;
        }

        Godot.Collections.Array<Vector2I> path = _grid.GetIdPath(from, to);

        for (int i = 1; i < path.Count; i++)
        {
            result.Add(path[i]);
        }

        return result;
    }


}
