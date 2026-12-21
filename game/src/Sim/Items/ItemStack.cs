using Godot;
using System;
namespace Remoria.Sim.Items;
public class ItemStack
{
    public ItemInfo Info { get; }
    public int Count { get; set; }

    public ItemStack(ItemInfo info, int count)
    {
        Info = info;
        Count = count;
    }
    
}
