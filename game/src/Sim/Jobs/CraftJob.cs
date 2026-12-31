using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Jobs;

public enum CraftStep
{
    Decide,       // is there enough on the drop-off?
    GoToInput,    // fetch a load
    FillDropoff,  // put the load down
    Craft,        // take from the drop-off and work
    Finish        // put the result in a crate
}

public class CraftJob : Job
{
    private const int LoadsOnDropoff = 5;   // the drop-off holds 5 crafts' worth

    public Vector2I StationTile { get; }
    public Room Room { get; }
    public override Vector2I Target => StationTile;

    private CraftStep _step = CraftStep.Decide;
    private Vector2I? _sourceTile;
    private bool _sourceInCrate;

    public CraftJob(Vector2I stationTile, Room room)
    {
        StationTile = stationTile;
        Room = room;
    }

    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {
        if (pawn.IsMoving || pawn.IsWorking)
        {
            return;
        }

        CraftInfo craft = Room.Type.Craft;
        Structure station = world.Structures.Get(StationTile);
        Vector2I? dropoff = station?.NearestPartTile(PartRole.Dropoff, StationTile);
        if (station == null || station.Info != craft.Station || dropoff == null)
        {
            Fail(pawn, world);   // the workbench is gone
            return;
        }

        // one input type for now (a pawn carries one stack)
        KeyValuePair<ItemInfo, int> input = First(craft.Inputs);
        int capacity = input.Value * LoadsOnDropoff;

        if (_step == CraftStep.Decide)
        {
            ItemStack onDropoff = world.Structures.GetDropoffContents(dropoff.Value);
            int have = onDropoff != null && onDropoff.Info == input.Key ? onDropoff.Count : 0;
            _step = have >= input.Value ? CraftStep.Craft : CraftStep.GoToInput;
        }
        else if (_step == CraftStep.GoToInput)
        {
            ItemStack onDropoff = world.Structures.GetDropoffContents(dropoff.Value);
            int have = onDropoff == null ? 0 : onDropoff.Count;
            FetchLoad(pawn, world, pathfinder, input.Key, capacity - have);
        }
        else if (_step == CraftStep.FillDropoff)
        {
            if (!GoTo(pawn, dropoff.Value, world, pathfinder))
            {
                return;
            }
            pawn.Carrying.Count = world.Structures.PutInDropoff(dropoff.Value, pawn.Carrying.Info, pawn.Carrying.Count, capacity);
            pawn.DropAll(world);   // anything that didn't fit
            _step = CraftStep.Decide;
        }
        else if (_step == CraftStep.Craft)
        {
            if (!GoTo(pawn, dropoff.Value, world, pathfinder))
            {
                return;
            }
            ItemStack taken = world.Structures.TakeFromDropoff(dropoff.Value, input.Value);
            if (taken == null || taken.Count < input.Value)
            {
                Fail(pawn, world);   // someone used it up
                return;
            }
            pawn.StartWork(craft.Time);
            _step = CraftStep.Finish;
        }
        else if (_step == CraftStep.Finish)
        {
            StoreOutputs(world, craft);
            IsDone = true;
        }
    }

    // One trip: take up to `wanted` from the nearest crate or ground pile.
    private void FetchLoad(Pawn pawn, World world, Pathfinder pathfinder, ItemInfo item, int wanted)
    {
        if (_sourceTile == null)
        {
            _sourceTile = world.FindNearestSource(item, pawn.Tile, out _sourceInCrate);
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

        ItemStack taken = world.TakeFromSource(_sourceTile.Value, _sourceInCrate, item, Mathf.Min(wanted, item.StackSize));
        _sourceTile = null;
        if (taken == null)
        {
            return;   // gone: look again next frame
        }
        pawn.Carrying = taken;
        _step = CraftStep.FillDropoff;
    }

    private void StoreOutputs(World world, CraftInfo craft)
    {
        foreach (KeyValuePair<ItemInfo, int> output in craft.Outputs)
        {
            int left = output.Value;
            Vector2I? crate = world.StorageService.FindOutputCrate(Room, output.Key);
            if (crate != null)
            {
                left = world.StorageService.PutInCrate(crate.Value, output.Key, left);
            }
            if (left > 0)
            {
                world.DropNearby(new ItemStack(output.Key, left), StationTile);
            }
        }
    }

    private static KeyValuePair<ItemInfo, int> First(Dictionary<ItemInfo, int> items)
    {
        foreach (KeyValuePair<ItemInfo, int> pair in items)
        {
            return pair;
        }
        return default;
    }
}