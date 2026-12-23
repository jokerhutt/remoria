namespace Remoria.Sim.Defs;

internal class StructureJson
{
    public string Kind { get; set; }
    public bool BlocksMovement { get; set; }
    public int[] Size { get; set; }
    public int MaxHp { get; set; }
    
    public int[] Sprite { get; set; }
    public HarvestJson Harvest { get; set; }
    
}