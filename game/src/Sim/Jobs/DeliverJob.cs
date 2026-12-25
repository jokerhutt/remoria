using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Items;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Jobs;

public enum DeliverStep
{
    GoToItem,
    GoToBlueprint
}

public class DeliverJob : Job
{
    
    public Vector2I BlueprintTile { get; }
    public ItemInfo Item { get; }
    private readonly Vector2I _sourceTile;
    private DeliverStep _step = DeliverStep.GoToItem;

    public DeliverJob(Vector2I blueprintTile, ItemInfo item, Vector2I sourceTile)
    {
        BlueprintTile = blueprintTile;
        Item = item;
        _sourceTile = sourceTile;
    }

    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {
        if (pawn.IsMoving)
        {
            return;
        }

        Blueprint blueprint = world.Blueprints.Get(BlueprintTile);
        if (blueprint == null)
        {
            DropCarried(pawn, world);   // ! blueprint cancelled or finished
            IsDone = true;
            return;
        }

        if (_step == DeliverStep.GoToItem)
        {
            if (pawn.Tile != _sourceTile)
            {
                if (!pawn.WalkTo(_sourceTile, pathfinder))
                {
                    IsDone = true;   // ! can't reach the pile
                }
                return;
            }

            ItemStack pile = world.Items.Get(_sourceTile);
            if (pile == null || pile.Info != Item || !pawn.PickUp(world, _sourceTile, blueprint.Needed(Item)))
            {
                IsDone = true;   // ! pile gone or changed
                return;
            }
            _step = DeliverStep.GoToBlueprint;
        }
        else if (_step == DeliverStep.GoToBlueprint)
        {
            if (pawn.Tile != BlueprintTile)
            {
                if (!pawn.WalkTo(BlueprintTile, pathfinder))
                {
                    DropCarried(pawn, world);   // ! can't reach blueprint
                    IsDone = true;
                }
                return;
            }

            int left = world.Blueprints.Deliver(BlueprintTile, pawn.Carrying.Info, pawn.Carrying.Count);
            pawn.Carrying.Count = left;
            DropCarried(pawn, world);   // drops leftovers, if any
            IsDone = true;
        }
    }
    
    private static void DropCarried(Pawn pawn, World world)
    {
        if (pawn.Carrying != null && pawn.Carrying.Count > 0)
        {
            world.DropNearby(pawn.Carrying, pawn.Tile);
        }
        pawn.Carrying = null;
    }

}