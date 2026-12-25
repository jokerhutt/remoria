using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Orders;

public class DesignationGrid
{
    private readonly StructureGrid _structures;
    private readonly HashSet<Vector2I> _harvestMarks = new HashSet<Vector2I>();
    public event Action Changed; 
    
    public DesignationGrid(StructureGrid structures)
    {
        _structures = structures;
    }
    
    public IEnumerable<Vector2I> GetHarvestMarks()
    {
        return _harvestMarks;
    }
    
    public bool IsMarkedForHarvest(Vector2I tile)
    {
        return _harvestMarks.Contains(tile);
    }
    
    public void MarkHarvest(Vector2I tile)
    {
        Structure structure = _structures.Get(tile);
        if (structure != null && structure.Info.Kind == StructureKind.Plant)
        {
            _harvestMarks.Add(tile);
            Changed?.Invoke();
        }
    }

    public void UnmarkHarvest(Vector2I tile)
    {
        _harvestMarks.Remove(tile);
        Changed?.Invoke();
    }

    
}