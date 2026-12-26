using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
using Remoria.Sim.Rooms;

namespace Remoria.View.Orders;

public class SelectTool : ITool
{

    private readonly World _world;
    private readonly Pathfinder _pathfinder;
    private readonly Action<Room> _onRoomClicked;

    public SelectTool(World world, Pathfinder pathfinder, Action<Room> onRoomClicked)
    {
        _world = world;
        _pathfinder = pathfinder;
        _onRoomClicked = onRoomClicked;
    }

    public void OnClick(Vector2I tile)
    {

        // clicks room
        Room room = _world.Rooms.Get(tile);
        if (room != null && room.Area.IsInside(tile))
        {
            _onRoomClicked(room);
            return;
        }
        
        // else
        Pawn pawn = _world.Pawns[0];
        List<Vector2I> path = _pathfinder.FindPath(pawn.Tile, tile);
        pawn.SetPath(path);
    }

    public void OnDragEnd(Rect2I area)
    {
       // 
    }
}