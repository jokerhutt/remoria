using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Jobs;

public enum HarvestStep
{
    GoToTarget,
    Work 
}

public class HarvestJob : Job
{
    
    public Vector2I TargetTile { get;  }
    private Vector2I? _standTile;
    private HarvestStep _step = HarvestStep.GoToTarget;
    public HarvestInfo Harvest { get; }

    public HarvestJob(Vector2I targetTile)
    {
        TargetTile = targetTile;
    }

    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {

        if (!world.Designations.IsMarkedForHarvest(TargetTile))
        {
           pawn.Interrupt();
           IsDone = true;
           return;
        }
        
        if (pawn.IsMoving || pawn.IsWorking)
        {
            return;
        }

        Structure target = world.Structures.Get(TargetTile);
        if (target == null)
        {
            world.Designations.UnmarkHarvest(TargetTile);
            IsDone = true;
            return;
        }

        if (_step == HarvestStep.GoToTarget)
        {
            _standTile ??= world.FindStandTile(TargetTile);

            if (_standTile == null)
            {
                IsDone = true;
                return;
            }

            if (pawn.Tile != _standTile.Value)
            {
                if (!pawn.WalkTo(_standTile.Value, pathfinder))
                {
                    IsDone = true;
                }
                return;
            }

            pawn.StartWork(target.Info.Harvest.Time);
            _step = HarvestStep.Work;

        }
        else if (_step == HarvestStep.Work)
        {
            HarvestInfo harvest = target.Info.Harvest;
            world.Structures.Remove(TargetTile);
            pathfinder.RefreshTile(TargetTile);
            world.Designations.UnmarkHarvest(TargetTile);
            world.DropNearby(new ItemStack(harvest.Yield, harvest.Amount), TargetTile);
            IsDone = true;
        }
        
    }
    

}