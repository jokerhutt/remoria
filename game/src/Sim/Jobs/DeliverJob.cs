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
    public BuildLayer Layer { get; }
    public ItemInfo Item { get; }
    private Vector2I? _sourceTile;
    private bool _sourceInCrate;
    private DeliverStep _step = DeliverStep.GoToItem;

    public DeliverJob(Vector2I blueprintTile, BuildLayer layer, ItemInfo item)
    {
        BlueprintTile = blueprintTile;
        Item = item;
        Layer = layer;
    }
    
    

    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {
        if (pawn.IsMoving)
        {
            return;
        }

        Blueprint blueprint = world.Blueprints.Get(BlueprintTile, Layer);
        if (blueprint == null)
        {
            pawn.DropAll(world);   // ! blueprint cancelled or finished
            IsDone = true;
            return;
        }

        if (_step == DeliverStep.GoToItem)
        {
            if (_sourceTile == null)
            {
                _sourceTile = world.FindNearestSource(Item, pawn.Tile, out _sourceInCrate);
                if (_sourceTile == null)
                {
                    Fail(pawn, world);   // none anywhere
                    return;
                }
            }

            if (!GoTo(pawn, _sourceTile.Value, world, pathfinder))
            {
                return;
            }

            ItemStack taken = world.TakeFromSource(_sourceTile.Value, _sourceInCrate, Item, blueprint.Needed(Item));
            if (taken == null)
            {
                _sourceTile = null;
                return;
            }

            pawn.Carrying = taken;
            _step = DeliverStep.GoToBlueprint;
        }
        else if (_step == DeliverStep.GoToBlueprint)
        {
            if (!GoTo(pawn, BlueprintTile, world, pathfinder))
            {
                return;
            }

            int left = world.Blueprints.Deliver(BlueprintTile, pawn.Carrying.Info, pawn.Carrying.Count, Layer);
            pawn.Carrying.Count = left;
            pawn.DropAll(world);   // drops leftovers, if any
            IsDone = true;
        }
    }
    


}