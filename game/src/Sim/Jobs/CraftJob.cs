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
    GoToInput,
    GoToStation,
    Work
}

public class CraftJob : Job
{
    
    public Vector2I StationTile { get; }
    public Room Room { get; }
    public override Vector2I Target => StationTile;

    private CraftStep _step = CraftStep.GoToInput;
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
        if (station == null || station.Info != craft.Station)
        {
            Fail(pawn, world);
            return;
        }


        if (_step == CraftStep.GoToInput)
        {
            FetchInput(pawn, world, pathfinder, craft);
        } 
        else if (_step == CraftStep.GoToStation)
        {
            if (!GoNextTo(pawn, StationTile, world, pathfinder))
            {
                return;
            }

            pawn.Carrying = null;
            pawn.StartWork(craft.Time);
            _step = CraftStep.Work;
        }
        else if (_step == CraftStep.Work)
        {
            StoreOutputs(world, craft);
            IsDone = true;
        }
    }

    private void FetchInput(Pawn pawn, World world, Pathfinder pathfinder, CraftInfo craft)
    {
        foreach (KeyValuePair<ItemInfo, int> input in craft.Inputs)
        {
            int carried = pawn.Carrying == null ? 0 : pawn.Carrying.Count;
            int missing = input.Value - carried;
            if (missing <= 0)
            {
                _step = CraftStep.GoToStation;
                return;
            }

            if (_sourceTile == null)
            {
                _sourceTile = world.FindNearestSource(input.Key, pawn.Tile, out _sourceInCrate);
                {
                    Fail(pawn, world);
                    return;
                }
            }

            if (!GoTo(pawn, _sourceTile.Value, world, pathfinder))
            {
                return;
            }

            ItemStack taken = world.TakeFromSource(_sourceTile.Value, _sourceInCrate, input.Key, missing);
            _sourceTile = null;
            if (taken == null)
            {
                return;
            }

            if (pawn.Carrying == null)
            {
                pawn.Carrying = taken;
            }
            else
            {
                pawn.Carrying.Count += taken.Count;
            }

            return;

        }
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




}