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
    public override Vector2I Target => TargetTile;
    private HarvestStep _step = HarvestStep.GoToTarget;

    public HarvestJob(Vector2I targetTile)
    {
        TargetTile = targetTile;
    }

    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {

        if (!world.Designations.IsMarkedForHarvest(TargetTile))
        {
            Fail(pawn, world);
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
            if (!GoNextTo(pawn, TargetTile, world, pathfinder))
            {
                return;
            }

            pawn.StartWork(target.Info.Harvest.Time);
            _step = HarvestStep.Work;

        }
        else if (_step == HarvestStep.Work)
        {
            HarvestInfo harvest = target.Info.Harvest;
            world.Structures.Remove(TargetTile);
            world.Designations.UnmarkHarvest(TargetTile);
            world.DropNearby(new ItemStack(harvest.Yield, harvest.Amount), TargetTile);
            IsDone = true;
        }
        
    }
    

}