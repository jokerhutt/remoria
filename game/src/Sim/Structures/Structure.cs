using Godot;

namespace Remoria.Sim.Structures;

public class Structure
{

    public StructureInfo Info { get; }
    public Vector2I Origin { get; }
    public Vector2I Size { get; }
    public int Hp { get; set; }

    public Structure(StructureInfo info, Vector2I origin)
    {
        Info = info;
        Origin = origin;
        Size = info.Size;
        Hp = info.MaxHp;
    }


}