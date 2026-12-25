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
        foreach (Vector2I tile in _world.StorageService.GetLooseItemTiles())
        {
            if (HasJobFor<HaulJob>(tile))
            {
                continue;
            }

            ItemStack item = _world.Items.Get(tile);
            Vector2I? target = _world.StorageService.FindStockpileTile(item.Info);
            if (target != null)
            {
                GD.Print($"Added Job for {target.Value} at {tile}");
                _jobs.Add(new HaulJob(tile, target.Value));
            }
        }
    }

    private void CreateConstructJobs()
    {
        foreach (Blueprint blueprint in _world.Blueprints.GetAll())
        {
            if (!blueprint.HasAllMaterials || HasJobFor<ConstructJob>(blueprint.Tile))
            {
                continue;
            }
            _jobs.Add(new ConstructJob(blueprint.Tile));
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
        foreach (Blueprint blueprint in _world.Blueprints.GetAll()) 
        {
            if (HasJobFor<DeliverJob>(blueprint.Tile))
            {
                continue;
            }

            foreach (ItemInfo item in blueprint.Info.Cost.Keys)
            {
                if (blueprint.Needed(item) <= 0)
                {
                    continue;
                }

                Vector2I? source = _world.Items.Find(item);
                if (source != null)
                {
                    _jobs.Add(new DeliverJob(blueprint.Tile, item, source.Value));
                    break;
                }

            }
            
        }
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
    
