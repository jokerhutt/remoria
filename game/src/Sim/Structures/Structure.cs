using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;

namespace Remoria.Sim.Structures;

public class Structure
{

    public StructureInfo Info { get; }
    public Vector2I Origin { get; }
    public Vector2I Size { get; }
    public int Hp { get; set; }
    public List<StructurePart> Parts { get; }
    
    private readonly Dictionary<Vector2I, ItemStack> _dropoffs = new Dictionary<Vector2I, ItemStack>();
    public IEnumerable<KeyValuePair<Vector2I, ItemStack>> Dropoffs => _dropoffs;

    public Structure(StructureInfo info, Vector2I origin)
    {
        Info = info;
        Origin = origin;
        Size = info.Size;
        Hp = info.MaxHp;
        Parts = info.Parts;
    }
    
    public StructurePart PartAt(Vector2I tile)
    {
        Vector2I offset = tile - Origin;
        foreach (StructurePart part in Parts)
        {
            if (part.Offset == offset)
            {
                return part;
            }
        }
        return null;
    }
    
    public ItemStack GetDropoff(Vector2I tile)
    {
        _dropoffs.TryGetValue(tile, out ItemStack stack);
        return stack;
    }
    
    public Vector2I? NearestPartTile(PartRole role, Vector2I from)
    {
        Vector2I? best = null;
        int bestDistance = int.MaxValue;
        foreach (StructurePart part in Parts)
        {
            if (part.Role != role)
            {
                continue;
            }
            Vector2I tile = Origin + part.Offset;
            int distance = Mathf.Abs(tile.X - from.X) + Mathf.Abs(tile.Y - from.Y);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = tile;
            }
        }
        return best;
    }
    
    internal int PutInDropoff(Vector2I tile, ItemInfo item, int count, int capacity)
    {
        ItemStack existing = GetDropoff(tile);
        if (existing != null && existing.Info != item)
        {
            return count;
        }
        int stored = existing == null ? 0 : existing.Count;
        int added = Mathf.Min(count, capacity - stored);
        if (added <= 0)
        {
            return count;
        }
        if (existing == null)
        {
            _dropoffs[tile] = new ItemStack(item, added);
        }
        else
        {
            existing.Count += added;
        }
        return count - added;
    }
    
    internal ItemStack TakeFromDropoff(Vector2I tile, int count)
    {
        ItemStack existing = GetDropoff(tile);
        if (existing == null)
        {
            return null;
        }
        int taken = Mathf.Min(count, existing.Count);
        existing.Count -= taken;
        if (existing.Count == 0)
        {
            _dropoffs.Remove(tile);
        }
        return new ItemStack(existing.Info, taken);
    }


}