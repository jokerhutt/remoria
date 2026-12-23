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

        if (!world.IsMarkedForHarvest(TargetTile))
        {
           pawn.Interrupt();
           IsDone = true;
           return;
        }
        
        if (pawn.IsMoving || pawn.IsWorking)
        {
            return;
        }

        Structure target = world.GetStructure(TargetTile);
        if (target == null)
        {
            world.UnmarkHarvest(TargetTile);
            IsDone = true;
            return;
        }

        if (_step == HarvestStep.GoToTarget)
        {
            _standTile ??= FindStandTile(world);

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
            world.RemoveStructure(TargetTile);
            pathfinder.RefreshTile(TargetTile);
            world.UnmarkHarvest(TargetTile);
            world.DropNearby(new ItemStack(harvest.Yield, harvest.Amount), TargetTile);
            IsDone = true;
        }
        
    }
    
    private Vector2I? FindStandTile(World world)
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                Vector2I tile = TargetTile + new Vector2I(dx, dy);
                if (world.InBounds(tile) && world.IsWalkable(tile))
                {
                    return tile;
                }
            }
        }
        return null;
    }
}