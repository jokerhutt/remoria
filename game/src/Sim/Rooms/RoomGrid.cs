using System;
using System.Collections.Generic;
using Godot;

namespace Remoria.Sim.Rooms;

public class RoomGrid
{
    private readonly List<Room> _rooms = new List<Room>();
    private readonly Dictionary<Vector2I, Room> _byTile = new Dictionary<Vector2I, Room>();
    public event Action Changed;

    public IEnumerable<Room> All => _rooms;

    public Room Get(Vector2I tile)
    {
        _byTile.TryGetValue(tile, out Room room);
        return room;
    }

    public void Add(Room room)
    {
        _rooms.Add(room);

        for (int y = room.Area.Position.Y; y < room.Area.End.Y; y++)
        {
            for (int x = room.Area.Position.X; x < room.Area.End.X; x++)
            {
                _byTile[new Vector2I(x, y)] = room;
            }
        }
        Changed?.Invoke();
        
    }

}