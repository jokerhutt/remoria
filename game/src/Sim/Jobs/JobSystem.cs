using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Items;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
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
        CreateHaulJobs();
        CreateHarvestJobs();
        CreateDeliverJobs();
        CreateConstructJobs();

        foreach (Pawn pawn in _world.Pawns) 
        {
            UpdatePawn(pawn);
        }
        
    }
    
    private bool HasJobFor<T>(Vector2I tile) where T : Job
    {
        foreach (Job job in _jobs)
        {
            if (job is T && job.Target == tile)
            {
                return true;
            }
        }
        return false;
    }
    
    // One haul job per loose item outside a stockpile.
    private void CreateHaulJobs()
    {
        foreach (Vector2I tile in _world.Items.GetLooseItemTiles())
        {
            if (HasJobFor<HaulJob>(tile))
            {
                continue;
            }

            ItemStack item = _world.Items.Get(tile);
            Vector2I? target = _world.StorageService.FindStorageTile(item.Info);
            if (target != null)
            {
                GD.Print($"Added Job for {target.Value} at {tile}");
                _jobs.Add(new HaulJob(tile, target.Value));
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
        if (pawn.CurrentJob == null)
        {
            pawn.CurrentJob = TakeFreeJob(pawn);
        }

        if (pawn.CurrentJob == null)
        {
            return;   // no jobs available -> stay idle
        }

        pawn.CurrentJob.Update(pawn, _world, _pathfinder);

        if (pawn.CurrentJob.IsDone)
        {
            _jobs.Remove(pawn.CurrentJob);
            pawn.CurrentJob = null;
        }
    }

    // Give the pawn the first job nobody has reserved.
    private Job TakeFreeJob(Pawn pawn)
    {
        foreach (Job job in _jobs)
        {
            if (job.Reserve(pawn))
            {
                return job;
            }
        }
        return null;
    }
    
}
    
