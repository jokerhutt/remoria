using Godot;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Remoria.Sim.Pawns;

public partial class Pawn : Sprite2D
{
    
    public string Name { get;  }
    public Direction Facing { get; private set; }
    public Vector2I Tile { get; private set; }

    private readonly Queue<Vector2I> _path = new Queue<Vector2I>();
    
    public Pawn (Vector2I startTile) {
        Tile = startTile;
    }

    public bool IsMoving
    {
        get { return _path.Count > 0; }
    }

    public void SetPath(List<Vector2I> path)
    {
        _path.Clear();

        foreach (Vector2I tile in path)
        {
            _path.Enqueue(tile);
        }
        
    }

    public void Step()
    {
        if (_path.Count == 0)
        {
            return;
        }

        Vector2I next = _path.Dequeue();
        Facing = GetDirection(Tile, next);
        Tile = next;
    }
    
    private static Direction GetDirection(Vector2I from, Vector2I to)
    {
        if (to.X > from.X)
        {
            return Direction.Right;
        }
        if (to.X < from.X)
        {
            return Direction.Left;
        }
        if (to.Y < from.Y)
        {
            return Direction.Up;
        }
        return Direction.Down;
    }
    
    
    
    
    







}
