using System.Collections.Generic;
using Remoria.Sim.Items;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Rooms;

public class CraftInfo
{
    public StructureInfo Station { get; }
    public Dictionary<ItemInfo, int> Inputs { get; }
    public Dictionary<ItemInfo, int> Outputs { get; }
    public float Time { get; }

    public CraftInfo(StructureInfo station, Dictionary<ItemInfo, int> inputs, Dictionary<ItemInfo, int> outputs, float time)
    {
        Station = station;
        Inputs = inputs;
        Outputs = outputs;
        Time = time;
    }
}