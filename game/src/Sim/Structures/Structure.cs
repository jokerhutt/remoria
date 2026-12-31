using System.Collections.Generic;
using Godot;

namespace Remoria.Sim.Structures;

public class Structure
{

    public StructureInfo Info { get; }
    public Vector2I Origin { get; }
    public Vector2I Size { get; }
    public int Hp { get; set; }
    public List<StructurePart> Parts { get; }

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


}