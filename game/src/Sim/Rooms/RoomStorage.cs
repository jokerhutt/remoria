using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;

namespace Remoria.Sim.Rooms;

public class RoomStorage
{

    public Dictionary<ItemInfo, int> Allocation { get; } = new Dictionary<ItemInfo, int>();
    

    public int Get(ItemInfo item)
    {
        Allocation.TryGetValue(item, out int crates);
        return crates;
    }

    public void Set(ItemInfo item, int crates, int crateCount)
    {
        int others = 0;
        foreach (KeyValuePair<ItemInfo, int> pair in Allocation)
        {
            if (pair.Key != item)
            {
                others += pair.Value;
            }

            Allocation[item] = Mathf.Clamp(crates, 0, crateCount - others);
        }

    }
    
}