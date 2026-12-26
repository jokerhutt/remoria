using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Items;

namespace Remoria.Sim.Floors;

public class FloorInfo : IBuildable
{
    
    public string Id { get; }
    public Vector2I Sprite { get; }
    public float MoveCost { get; }
    public Dictionary<ItemInfo, int> Cost { get; }
    public float BuildTime { get; }
    public BuildLayer Layer => BuildLayer.Floor;
    
    public FloorInfo(string id, Vector2I sprite, float moveCost, Dictionary<ItemInfo, int> cost, float buildTime)
    {
        Id = id;
        Sprite = sprite;
        MoveCost = moveCost;
        Cost = cost;
        BuildTime = buildTime;
    }

    private static readonly Dictionary<string, FloorInfo> ById = new Dictionary<string, FloorInfo>();
    public static IEnumerable<FloorInfo> All => ById.Values;

    public static FloorInfo Get(string id)
    {
        return ById[id];
    }

    public static bool TryGet(string id, out FloorInfo info)
    {
        return ById.TryGetValue(id, out info);
    }

    internal static void Register(FloorInfo info)
    {
        ById.Add(info.Id, info);
    }
    
}