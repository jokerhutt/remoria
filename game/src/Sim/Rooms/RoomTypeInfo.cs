using System.Collections.Generic;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Rooms;

public class RoomTypeInfo
{
    public string Id { get; }
    public List<StructureInfo> Core { get; }
    
    
    public bool HasWorkers
    {
        get
        {
            foreach (StructureInfo furniture in Core)
            {
                if (furniture.Workers > 0f)
                {
                    return true;
                }
            }
            return false;
        }
    }
    
    public bool HasStorage
    {
        get
        {
            foreach (StructureInfo furniture in Core)
            {
                if (furniture.Storage != null)
                {
                    return true;
                }
            }
            return false;
        }
    }
    

    public RoomTypeInfo(string id, List<StructureInfo> core)
    {
        Id = id;
        Core = core;
    }

    public bool Allows(StructureInfo furniture)
    {
        return Core.Contains(furniture);
    }
    
    private static readonly Dictionary<string, RoomTypeInfo> ById = new Dictionary<string, RoomTypeInfo>();
    public static IEnumerable<RoomTypeInfo> All => ById.Values;
    
    public static RoomTypeInfo Get(string id)
    {
        return ById[id];
    }

    public static bool TryGet(string id, out RoomTypeInfo info)
    {
        return ById.TryGetValue(id, out info);
    }

    internal static void Register(RoomTypeInfo info)
    {
        ById.Add(info.Id, info);
    }
    
    
}