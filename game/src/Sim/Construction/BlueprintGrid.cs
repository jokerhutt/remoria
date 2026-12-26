using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Construction;

public class BlueprintGrid
{
   
    private readonly Dictionary<(Vector2I, BuildLayer), Blueprint> _blueprints = new Dictionary<(Vector2I, BuildLayer), Blueprint>();
    public IEnumerable<Blueprint> All => _blueprints.Values;
    public event Action Changed;
    
    

    
    public int Deliver(Vector2I tile, ItemInfo item, int count, BuildLayer layer)
    {
        Blueprint blueprint = Get(tile, layer);
        if (blueprint == null)
        {
            return count;
        }
        int left = blueprint.Deliver(item, count);
        Changed?.Invoke();
        return left;
    }
    
    public void AddWork(Vector2I tile, float seconds, BuildLayer layer)
    {
        Blueprint blueprint = Get(tile, layer);
        if (blueprint == null)
        {
            return;
        }
        blueprint.AddWork(seconds);
        Changed?.Invoke();
    }
    
    public void Place(IBuildable info, Vector2I tile)
    {
        _blueprints[(tile, info.Layer)] = new Blueprint(info, tile);
        Changed?.Invoke();
    }

    public Blueprint Get(Vector2I tile, BuildLayer layer)
    {
        _blueprints.TryGetValue((tile, layer), out Blueprint blueprint);
        return blueprint;
    }

    public void Remove(Vector2I tile, BuildLayer layer)
    {
        if (_blueprints.Remove((tile, layer)))
        {
            Changed?.Invoke();
        }
    }

    
}