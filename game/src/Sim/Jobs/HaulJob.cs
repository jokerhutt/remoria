using Godot;
using Remoria.Sim.Items;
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
    public bool FromCrate { get; }

    public HaulJob(Vector2I itemtile, Vector2I targetTile, bool fromCrate = false)
    {
        ItemTile = itemtile;
        TargetTile = targetTile;
        FromCrate = fromCrate;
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
            
            ItemStack pile = FromCrate ? world.StorageService.GetCrateContents(ItemTile) : world.Items.Get(ItemTile);
            int space = world.StorageService.GetFreeSpace(TargetTile);
            if (pile == null || space <= 0)
            {
                IsDone = true;
                return;
            }

            int amount = Mathf.Min(pile.Count, Mathf.Min(space, pile.Info.StackSize));
            pawn.Carrying = FromCrate
                ? world.StorageService.TakeFromCrate(ItemTile, amount)
                : world.Items.Take(ItemTile, amount);
            _step = HaulStep.GoToTarget;
        }
        else if (_step == HaulStep.GoToTarget)
        {
            if (!GoTo(pawn, TargetTile, world, pathfinder))
            {
                return;
            }

            // put it in the crate
            int left = world.StorageService.PutInCrate(TargetTile, pawn.Carrying.Info, pawn.Carrying.Count);
            if (left == 0)
            {
                pawn.Carrying = null;
                IsDone = true;
                return;
            }
            pawn.Carrying.Count = left;

            // didn't all fit: try another crate for the same item
            Vector2I? next = world.StorageService.FindStorageTile(pawn.Carrying.Info);
            if (next != null)
            {
                TargetTile = next.Value;
            }
            else
            {
                Fail(pawn, world);   // no room anywhere: drop the rest nearby
            }
        }
    }
}