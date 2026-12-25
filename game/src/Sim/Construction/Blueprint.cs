using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Construction;

public class Blueprint
{
    public StructureInfo Info { get; }
    public Vector2I Tile { get; }
    public Dictionary<ItemInfo, int> Delivered { get; } = new Dictionary<ItemInfo, int>();
    
    public float WorkDone { get; private set; }

    public float BuildProgress => Info.BuildTime > 0f ? Mathf.Min(WorkDone / Info.BuildTime, 1f) : 1f;

    public Blueprint(StructureInfo info, Vector2I tile)
    {
        Info = info;
        Tile = tile;
    }

    public void AddWork(float seconds)
    {
        WorkDone += seconds;
    }
    
    public float DeliveredProgress
    {
        get
        {
            int required = 0;
            int delivered = 0;
            foreach (KeyValuePair<ItemInfo, int> pair in Info.Cost)
            {
                required += pair.Value;
                delivered += pair.Value - Needed(pair.Key);
            }
            return required == 0 ? 1f : (float)delivered / required;
        }
    }

    public int Needed(ItemInfo item)
    {
        if (!Info.Cost.TryGetValue(item, out int required))
        {
            return 0;
        }

        Delivered.TryGetValue(item, out int delivered);
        return required - delivered;
    }

    public bool HasAllMaterials
    {
        get
        {
            foreach (ItemInfo item in Info.Cost.Keys)
            {
                if (Needed(item) > 0)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public int Deliver(ItemInfo item, int count)
    {
        int accepted = Mathf.Min(count, Needed(item));
        if (accepted <= 0)
        {
            return count;
        }

        Delivered.TryGetValue(item, out int current);
        Delivered[item] = current + accepted;
        return count - accepted;
    }
    
}