using System.Collections.Generic;

namespace Remoria.Sim.Defs;

public class CraftJson
{
    public string Station { get; set; }
    public Dictionary<string, int> Inputs { get; set; }
    public Dictionary<string, int> Outputs { get; set; }
    public float Time { get; set; }
}