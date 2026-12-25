using Godot;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Jobs;

public abstract class Job
{
    public Pawn ReservedBy { get; private set;  }
    public bool IsDone { get; protected set; }
    private Vector2I? _standTile;
    public abstract Vector2I Target { get; }

    public abstract void Update(Pawn pawn, World world, Pathfinder pathfinder);
    
    public bool Reserve(Pawn pawn)
    {
        if (ReservedBy != null)
        {
            return false;
        }

        ReservedBy = pawn;
        return true;
    }
    
    protected bool GoTo(Pawn pawn, Vector2I tile, World world, Pathfinder pathfinder)
    {
        if (pawn.Tile == tile)
        {
            return true;
        }

        if (!pawn.WalkTo(tile, pathfinder))
        {
            Fail(pawn, world); // can't reach it: drops items too
        }
        return false;
    }
    
    protected bool GoNextTo(Pawn pawn, Vector2I target, World world, Pathfinder pathfinder)
    {
        _standTile ??= world.FindStandTile(target);

        if (_standTile == null)
        {
            Fail(pawn, world);
            return false;
        }

        return GoTo(pawn, _standTile.Value, world, pathfinder);
    }
    
    protected void Fail(Pawn pawn, World world)
    {
        pawn.Interrupt();
        pawn.DropAll(world);
        IsDone = true;
    }

    public void Release()
    {
        ReservedBy = null;
    }

}