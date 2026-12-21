using Godot;
using System;
using System.Collections.Generic;
namespace Remoria.Sim.Items;
public class ItemInfo
{
    
    public String Id { get;  }
    public int StackSize { get;  }
    public Vector2I Sprite { get;  }
    
    public ItemInfo(string id, int stackSize, Vector2I sprite)
    {
        Id = id;
        StackSize = stackSize;
        Sprite = sprite;
    }

    private static readonly Dictionary<string, ItemInfo> ById = new Dictionary<string, ItemInfo>();

    public static IEnumerable<ItemInfo> All => ById.Values;

    public static ItemInfo Get(string id)
    {
        return ById[id];
    }

    public static bool TryGet(string id, out ItemInfo info)
    {
        return ById.TryGetValue(id, out info);
    }

    internal static void Register(ItemInfo info)
    {
        ById.Add(info.Id, info);
    }
    
    
}
