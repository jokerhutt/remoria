using Remoria.Sim.Items;

namespace Remoria.Sim.Structures;

public class HarvestInfo
{
    public float Time { get; }       // seconds of work
    public ItemInfo Yield { get; }   // what drops, e.g. wood
    public int Amount { get; }       // how many

    public HarvestInfo(float time, ItemInfo yield, int amount)
    {
        Time = time;
        Yield = yield;
        Amount = amount;
    }
}