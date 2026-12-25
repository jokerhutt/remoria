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
    public override Vector2I Target => BlueprintTile;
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
            pawn.DropAll(world);   // ! blueprint cancelled or finished
            IsDone = true;
            return;
        }

        if (_step == DeliverStep.GoToItem)
        {
            if (!GoTo(pawn, _sourceTile, world, pathfinder))
            {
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
            if (!GoTo(pawn, BlueprintTile, world, pathfinder))
            {
                return;
            }

            int left = world.Blueprints.Deliver(BlueprintTile, pawn.Carrying.Info, pawn.Carrying.Count);
            pawn.Carrying.Count = left;
            pawn.DropAll(world);   // drops leftovers, if any
            IsDone = true;
        }
    }

}