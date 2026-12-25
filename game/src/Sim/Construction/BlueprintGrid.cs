using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Construction;

public class BlueprintGrid
{
   
    private readonly Dictionary<Vector2I, Blueprint> _blueprints = new Dictionary<Vector2I, Blueprint>();
    public event Action Changed;

    
    public int Deliver(Vector2I tile, ItemInfo item, int count)
    {
        Blueprint blueprint = Get(tile);
        if (blueprint == null)
        {
            return count;
        }
        int left = blueprint.Deliver(item, count);
        Changed?.Invoke();
        return left;
    }
    
    public void AddWork(Vector2I tile, float seconds)
    {
        Blueprint blueprint = Get(tile);
        if (blueprint == null)
        {
            return;
        }
        blueprint.AddWork(seconds);
        Changed?.Invoke();
    }
    
    public void Place(StructureInfo info, Vector2I tile)
    {
        _blueprints[tile] = new Blueprint(info, tile);
        Changed?.Invoke();
    }

    public Blueprint Get(Vector2I tile)
    {
        _blueprints.TryGetValue(tile, out Blueprint blueprint);
        return blueprint;
    }

    public void Remove(Vector2I tile)
    {
        if (_blueprints.Remove(tile))
        {
            Changed?.Invoke();
        }
    }
    
    public IEnumerable<Blueprint> GetAll()
    {
        return _blueprints.Values;
    }


    
}