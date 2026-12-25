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
    
    // One haul job per loose item outside a stockpile.
    private void CreateHaulJobs()
    {
        foreach (Vector2I tile in _world.StorageService.GetLooseItemTiles())
        {
            if (HasHaulJobFor(tile))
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
            if (!blueprint.HasAllMaterials || HasConstructJobFor(blueprint.Tile))
            {
                continue;
            }
            _jobs.Add(new ConstructJob(blueprint.Tile));
        }
    }
    
    private bool HasConstructJobFor(Vector2I tile)
    {
        foreach (Job job in _jobs)
        {
            if (job is ConstructJob construct && construct.BlueprintTile == tile)
            {
                return true;
            }
        }
        return false;
    }


    private void CreateHarvestJobs()
    {
        foreach (Vector2I tile in _world.Designations.GetHarvestMarks()) 
        {
            if (HasHarvestJobFor(tile))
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
            if (HasDeliverJobFor(blueprint.Tile))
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
    
    private bool HasDeliverJobFor(Vector2I tile)
    {
        foreach (Job job in _jobs)
        {
            if (job is DeliverJob deliver && deliver.BlueprintTile == tile)
            {
                return true;
            }
        }
        return false;
    }

    private bool HasHarvestJobFor(Vector2I tile)
    {
        foreach (Job job in _jobs)
        {
            if (job is HarvestJob harvest && harvest.TargetTile == tile)
            {
                return true;
            }
        }
        return false;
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

    private bool HasHaulJobFor(Vector2I itemTile)
    {
        foreach (Job job in _jobs)
        {
            if (job is HaulJob haul && haul.ItemTile == itemTile)
            {
                return true;
            }
        }
        return false;
    }
    
}
    
