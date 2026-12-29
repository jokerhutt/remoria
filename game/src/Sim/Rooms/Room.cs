using Godot;

namespace Remoria.Sim.Rooms;

public class Room
{
    public RoomTypeInfo Type { get; }
    public RoomArea Area { get; }
    public RoomStorage Storage { get; }
    public Workplace Workplace { get; }
    
    public Room(RoomTypeInfo type, RoomArea area)
    {
        Type = type;
        Area = area;
        if (type.HasStorage)
        {
            Storage = new RoomStorage();
        }

        if (type.HasWorkers)
        {
            Workplace = new Workplace();
        }
    }
    
}