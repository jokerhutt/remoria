using Godot;
using System.Collections.Generic;

namespace Remoria.Sim.Pawns;

public class Pawn
{

    private float _stepElapsed;
    private float _stepDuration;

    public float StepProgress => _stepDuration > 0f ? _stepElapsed / _stepDuration : 1f;
    
    public string Name { get;  }
    public Direction Facing { get; private set; }
    public Vector2I Tile { get; private set; }
    public Vector2I PreviousTile { get; private set; }

    private readonly Queue<Vector2I> _path = new Queue<Vector2I>();
    
    public Pawn (Vector2I startTile) {
        Tile = startTile;
        PreviousTile = startTile;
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

    public void Update(float delta, float baseStepTime)
    {
        if (_stepDuration == 0f)
        {
            if (!StartNextStep(baseStepTime))
            {
                return;
            }
        }

        _stepElapsed += delta;

        while (_stepElapsed >= _stepDuration)
        {
            _stepElapsed -= _stepDuration;

            if (!StartNextStep(baseStepTime))
            {
                PreviousTile = Tile;
                _stepElapsed = 0f;
                _stepDuration = 0f;
                return;
            }
        }
    }

    private bool StartNextStep(float baseStepTime)
    {
        if (_path.Count == 0)
        {
            return false;
        }

        Vector2I next = _path.Dequeue();
        bool diagonal = next.X != Tile.X && next.Y != Tile.Y;
        _stepDuration = diagonal ? baseStepTime * 1.41421356f : baseStepTime;

        PreviousTile = Tile;
        Facing = GetDirection(Tile, next);
        Tile = next;
        return true;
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
