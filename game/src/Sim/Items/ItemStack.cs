using Godot;
using System;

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
