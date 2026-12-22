using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Jobs;

public abstract class Job
{
    public Pawn ReservedBy { get; private set;  }
    public bool IsDone { get; protected set; }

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

    public void Release()
    {
        ReservedBy = null;
    }

}