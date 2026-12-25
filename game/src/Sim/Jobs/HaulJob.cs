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
            if (IsPawnOnItem(pawn))
            {
                if (!pawn.PickUp(world, ItemTile))
                {
                    IsDone = true; // ! item gone -> nothing to haul
                    return;
                }
                _step = HaulStep.GoToTarget; // go to target
            }
            else if (!pawn.WalkTo(ItemTile, pathfinder))
            {
                IsDone = true; // ! can't reach item
            }
        }
        else if (_step == HaulStep.GoToTarget)
        {
            if (pawn.Tile != TargetTile)
            {
                if (!pawn.WalkTo(TargetTile, pathfinder))
                {
                    pawn.Drop(world, pawn.Tile); // ! can't reach stockpile
                    pawn.Carrying = null;
                    IsDone = true;
                }
            }
            else
            {
                if (pawn.Drop(world, TargetTile))
                {
                    IsDone = true;   // everything dropped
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
                    world.DropNearby(pawn.Carrying, pawn.Tile);   // stockpiles full
                    pawn.Carrying = null;
                    IsDone = true;
                }
            }
            
        }
        
        
    }

    private bool IsPawnOnItem(Pawn pawn)
    {
        return pawn.Tile == ItemTile;
    }

}