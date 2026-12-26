using System.Collections.Generic;

namespace Remoria.Sim.Defs;

public class FloorJson
{
    public float MoveCost { get; set; }
    public float BuildTime { get; set; }
    public Dictionary<string, int> Cost { get; set; }
    public int[] Sprite { get; set; }
}