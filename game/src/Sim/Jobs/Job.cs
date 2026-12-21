using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Jobs;

public abstract class Job
{
    private Pawn ReservedBy { get; set;  }
    public bool IsDone { get; protected set; }

    public abstract void Update(Pawn pawn, World world, Pathfinder pathfinder);

}