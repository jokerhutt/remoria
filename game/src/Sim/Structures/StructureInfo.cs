using System.Collections.Generic;
using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Items;
using Remoria.Sim.Rooms;

namespace Remoria.Sim.Structures;

public class StructureInfo : IBuildable
{
    public string Id { get;  }
    public StructureKind Kind { get; }
    public bool BlocksMovement;
    public Vector2I Size;
    public int MaxHp;
    public Vector2I Sprite { get; }
    public HarvestInfo Harvest { get; }
    public float Workers { get; }
    
    public RoomTypeInfo Room { get; internal set; }
    public bool IsCore { get; internal set; }
    
    public Dictionary<ItemInfo, int> Cost { get; }
    public float BuildTime { get; }
    public StorageInfo Storage { get; }
    public List<StructurePart> Parts { get; }

    public BuildLayer Layer => BuildLayer.Structure;

    public StructureInfo(string id, StructureKind kind, bool blocksMovement, Vector2I size, int maxHp, Vector2I sprite, HarvestInfo harvest, StorageInfo storage, Dictionary<ItemInfo, int> cost, float buildTime, float workers,  List<StructurePart> parts)
    {
        Id = id;
        Kind = kind;
        BlocksMovement = blocksMovement;
        Size = size;
        Sprite = sprite;
        MaxHp = maxHp;
        Harvest = harvest;
        Storage = storage;
        Cost = cost;
        BuildTime = buildTime;
        Workers = workers;
        Parts = parts;
    }
    
    private static readonly Dictionary<string, StructureInfo> ById = new Dictionary<string, StructureInfo>();
    public static IEnumerable<StructureInfo> All => ById.Values;

    public static StructureInfo Get(string id)
    {
        return ById[id];
    }

    public static bool TryGet(string id, out StructureInfo info)
    {
        return ById.TryGetValue(id, out info);
    }

    internal static void Register(StructureInfo info)
    {
        ById.Add(info.Id, info);
    }

}