using Godot;

namespace Remoria.Sim.Structures;

public enum PartRole
{
    Body,
    Station,
    Dropoff
}

public class StructurePart
{
    
    public Vector2I Offset { get; }
    public PartRole Role { get; }
    public Vector2I Sprite { get; }

    public StructurePart(Vector2I offset, PartRole role, Vector2I sprite)
    {
        Offset = offset;
        Role = role;
        Sprite = sprite;
    }
    
    
    
}