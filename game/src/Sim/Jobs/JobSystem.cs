using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Items;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Jobs;

public class JobSystem
{

    private readonly World _world;
    private readonly Pathfinder _pathfinder;
    private readonly List<Job> _jobs = new List<Job>();

    public JobSystem(World world, Pathfinder pathfinder)
    {
        _world = world;
        _pathfinder = pathfinder;
    }

    public void Update()
    {
        CreateWorkplaceJobs();
        CreateOddJobs();

        foreach (Pawn pawn in _world.Pawns) 
        {
            UpdatePawn(pawn);
        }
        
    }
    
    private bool HasJobFor<T>(Vector2I tile) where T : Job
    {
        foreach (Job job in AllJobs())
        {
            if (job is T && job.Target == tile)
            {
                return true;
            }
        }
        return false;
    }
    
    private IEnumerable<Job> AllJobs()
    {
        foreach (Job job in _jobs)
        {
            yield return job;
        }
        foreach (Room room in _world.Rooms.All)
        {
            if (room.Workplace == null)
            {
                continue;
            }
            foreach (Job job in room.Workplace.Jobs)
            {
                yield return job;
            }
        }
    }

    private void CreateOddJobs()
    {
        CreateHaulJobs();
        CreateHarvestJobs();
        CreateDeliverJobs();
        CreateConstructJobs();
    }
    
    // One haul job per loose item outside a stockpile.

    private void CreateWorkplaceJobs()
    {
        foreach (Room room in _world.Rooms.All)
        {
            if (room.Workplace == null || room.Workplace.Workers.Count == 0)
            {
                continue;
            }

            if (room.Type.IsWarehouse)
            {
                CreateWarehouseHaulJobs(room);
            }

            if (room.Type.IsWorkshop)
            {
                CreateCraftJobs(room);
            }
        }
    }

    private void CreateWarehouseHaulJobs(Room room)
    {
        
        HashSet<Vector2I> busy = CratesBeingFilled();
        
        foreach (Vector2I tile in _world.Items.GetLooseItemTiles())
        {
            if (HasJobFor<HaulJob>(tile))
            {
                continue;
            }

            ItemStack item = _world.Items.Get(tile);
            Vector2I? target = _world.StorageService.FindStorageTile(item.Info, room, busy);
            if (target != null)
            {
                room.Workplace.Jobs.Add(new HaulJob(tile, target.Value));
                busy.Add(target.Value);
            }
        }
        
        foreach (Room other in _world.Rooms.All)
        {
            if (other.Storage == null || other.Type.IsWarehouse)
            {
                continue;
            }

            foreach (KeyValuePair<Vector2I, ItemStack> crate in other.Storage.Contents)
            {
                if (HasJobFor<HaulJob>(crate.Key))
                {
                    continue;
                }

                Vector2I? target = _world.StorageService.FindStorageTile(crate.Value.Info, room, busy);
                if (target != null)
                {
                    room.Workplace.Jobs.Add(new HaulJob(crate.Key, target.Value, true));
                    busy.Add(target.Value);
                }
            }
        }
        
    }
    
    private void CreateHaulJobs()
    {
        HashSet<Vector2I> busy = CratesBeingFilled();
        foreach (Vector2I tile in _world.Items.GetLooseItemTiles())
        {
            if (HasJobFor<HaulJob>(tile))
            {
                continue;
            }

            ItemStack item = _world.Items.Get(tile);
            Vector2I? target = _world.StorageService.FindStorageTile(item.Info, busy);
            if (target != null)
            {
                _jobs.Add(new HaulJob(tile, target.Value));
                busy.Add(target.Value);
            }
        }
        
        foreach (Room workshop in _world.Rooms.All)
        {
            if (!workshop.Type.IsWorkshop || workshop.Storage == null)
            {
                continue;
            }

            foreach (Room other in _world.Rooms.All)
            {
                if (other.Storage == null || other.Type.IsWarehouse)
                {
                    continue;
                }

                foreach (KeyValuePair<Vector2I, ItemStack> crate in other.Storage.Contents)
                {
                    if (HasJobFor<HaulJob>(crate.Key))
                    {
                        continue;
                    }

                    Vector2I? target = _world.StorageService.FindStorageTile(crate.Value.Info, busy);
                    if (target != null)
                    {
                        _jobs.Add(new HaulJob(crate.Key, target.Value, true));
                        busy.Add(target.Value);
                    }
                }
            }
        }
        
    }

    private void CreateConstructJobs()
    {
        foreach (Blueprint blueprint in _world.Blueprints.All)
        {
            if (!blueprint.HasAllMaterials || WaitsForFloor(blueprint) || HasJobFor<ConstructJob>(blueprint.Tile))
            {
                continue;
            }
            _jobs.Add(new ConstructJob(blueprint.Tile, blueprint.Info.Layer));
        }
    }

    private void CreateCraftJobs(Room room)
    {
        CraftInfo craft = room.Type.Craft;
        Rect2I inside = room.Area.Interior;
        for (int y = inside.Position.Y; y < inside.End.Y; y++)
        {
            for (int x = inside.Position.X; x < inside.End.X; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                if (!IsFreeStation(tile, craft))
                {
                    continue;
                }

                if (!CanCraft(room, craft, tile))
                {
                    continue;
                }
                
                room.Workplace.Jobs.Add(new CraftJob(tile, room));
                
            }
        }
    }
    
    private bool IsFreeStation(Vector2I tile, CraftInfo craft)
    {
        Structure structure = _world.Structures.Get(tile);
        if (structure == null || structure.Info != craft.Station)
        {
            return false;
        }

        if (structure.PartAt(tile).Role != PartRole.Station)
        {
            return false;
        }

        return !HasJobFor<CraftJob>(tile);
    }
    
    private bool CanCraft(Room room, CraftInfo craft, Vector2I station)
    {
        Structure bench = _world.Structures.Get(station);
        Vector2I? dropoff = bench?.NearestPartTile(PartRole.Dropoff, station);

        foreach (KeyValuePair<ItemInfo, int> input in craft.Inputs)
        {
            ItemStack onDropoff = dropoff != null ? _world.Structures.GetDropoffContents(dropoff.Value) : null;
            bool enoughOnDropoff = onDropoff != null && onDropoff.Info == input.Key && onDropoff.Count >= input.Value;
            if (!enoughOnDropoff && _world.FindNearestSource(input.Key, station, out bool _) == null)
            {
                return false;
            }
        }
        foreach (ItemInfo output in craft.Outputs.Keys)
        {
            if (_world.StorageService.FindOutputCrate(room, output) == null)
            {
                return false;
            }
        }
        return true;
    }
    
    private HashSet<Vector2I> CratesBeingFilled()
    {
        HashSet<Vector2I> crates = new HashSet<Vector2I>();
        foreach (Job job in AllJobs())
        {
            if (job is HaulJob haul)
            {
                crates.Add(haul.TargetTile);
            }
        }
        return crates;
    }


    private void CreateHarvestJobs()
    {
        foreach (Vector2I tile in _world.Designations.GetHarvestMarks()) 
        {
            if (HasJobFor<HarvestJob>(tile))
            {
                continue;
            } 
            _jobs.Add(new HarvestJob(tile));
        }
    }

    private void CreateDeliverJobs()
    {
        foreach (Blueprint blueprint in _world.Blueprints.All)
        {
            if (WaitsForFloor(blueprint) || HasJobFor<DeliverJob>(blueprint.Tile))
            {
                continue;
            }

            foreach (ItemInfo item in blueprint.Info.Cost.Keys)
            {
                if (blueprint.Needed(item) <= 0)
                {
                    continue;
                }

                if (_world.FindNearestSource(item, blueprint.Tile, out bool _) != null)
                {
                    _jobs.Add(new DeliverJob(blueprint.Tile, blueprint.Info.Layer, item));
                    break;
                }
            }
        }
    }
    
    private bool WaitsForFloor(Blueprint blueprint)
    {
        return blueprint.Info.Layer == BuildLayer.Structure
               && _world.Blueprints.Get(blueprint.Tile, BuildLayer.Floor) != null;
    }
    
    private void UpdatePawn(Pawn pawn)
    {
        // if pawn has no job, have it take a free job
        if (pawn.CurrentJob == null)
        {
            pawn.CurrentJob = TakeFreeJob(pawn);
        }

        // if no jobs available, do nothing
        if (pawn.CurrentJob == null)
        {
            return;   
        }

        // update pawn state
        pawn.CurrentJob.Update(pawn, _world, _pathfinder);

        // if job finished, free the pawn
        if (pawn.CurrentJob.IsDone)
        {
            RemoveJob(pawn.CurrentJob);
            pawn.CurrentJob = null;
        }
    }
    
    private void RemoveJob(Job job)
    {
        if (_jobs.Remove(job))
        {
            return;
        }
        foreach (Room room in _world.Rooms.All)
        {
            if (room.Workplace != null && room.Workplace.Jobs.Remove(job))
            {
                return;
            }
        }
    }

    // Give the pawn the first job nobody has reserved.
    private Job TakeFreeJob(Pawn pawn)
    {
        if (pawn.Employer != null)
        {
            Job work = Reserve(pawn.Employer.Workplace.Jobs, pawn);
            if (work != null)
            {
                return work;
            }
        }
        return Reserve(_jobs, pawn);
    }

    private Job Reserve(List<Job> jobs, Pawn pawn)
    {
        foreach (Job job in jobs)
        {
            if (job.Reserve(pawn))
            {
                return job;
            }
        }
        return null;
    }
    
}
    
