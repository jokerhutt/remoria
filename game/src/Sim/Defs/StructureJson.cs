using System.Collections.Generic;

namespace Remoria.Sim.Defs;

internal class StructureJson
{
    public string Kind { get; set; }
    public bool BlocksMovement { get; set; }
    public int[] Size { get; set; }
    public int MaxHp { get; set; }
    
    public int[] Sprite { get; set; }
    public HarvestJson Harvest { get; set; }
    public Dictionary<string, int> Cost { get; set; }
    public float BuildTime { get; set; }
    public StorageJson Storage { get; set; }
    
    public float Workers { get; set; }
    public List<PartJson> Parts { get; set; }
    
    
}