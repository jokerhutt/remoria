using Godot;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Jobs;

public enum HaulStep
{
    GoToItem,
    GoToTarget
}

public class HaulJob : Job
{
    
    public Vector2I ItemTile { get; }
    public override Vector2I Target => ItemTile;
    public Vector2I TargetTile { get; private set; }

    private HaulStep _step = HaulStep.GoToItem;

    public HaulJob(Vector2I itemtile, Vector2I targetTile)
    {
        ItemTile = itemtile;
        TargetTile = targetTile;
    }

    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {
        if (pawn.IsMoving)
        {
            return;
        }

        if (_step == HaulStep.GoToItem)
        {
            if (!GoTo(pawn, ItemTile, world, pathfinder))
            {
                return;
            }
            
            if (!pawn.PickUp(world, ItemTile))
            {
                IsDone = true;   // item gone
                return;
            }
            _step = HaulStep.GoToTarget;
        }
        else if (_step == HaulStep.GoToTarget)
        {
            if (!GoTo(pawn, TargetTile, world, pathfinder))
            {
                return;
            }
            
            if (pawn.Drop(world, TargetTile))
            {
                IsDone = true;
                return;
            }

            // some is left over: find the next stockpile tile with room
            Vector2I? next = world.StorageService.FindStockpileTile(pawn.Carrying.Info);
            if (next != null)
            {
                TargetTile = next.Value;   // walks there next frame
            }
            else
            {
                Fail(pawn, world);
            }
            
        }
    }
}