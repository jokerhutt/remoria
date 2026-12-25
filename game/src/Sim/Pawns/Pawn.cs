using System;
using Godot;
using System.Collections.Generic;
using Remoria.Sim.Items;
using Remoria.Sim.Jobs;
using Remoria.Sim.Pathfinding;

namespace Remoria.Sim.Pawns;

public class Pawn
{

    private float _stepElapsed;
    private float _stepDuration;

    public float StepProgress => _stepDuration > 0f ? _stepElapsed / _stepDuration : 1f;
    
    public string Name { get;  }

    public float Speed { get; set; } = 4.0f;
    
    public Direction Facing { get; private set; }
    public Vector2I Tile { get; private set; }
    public Vector2I PreviousTile { get; private set; }
    
    private float _workRemaining;
    public bool IsWorking => _workRemaining > 0f;
    
    public Job CurrentJob { get; set; }
    
    public ItemStack Carrying { get; set; }
    
    private Action<float> _onWork;

    private readonly Queue<Vector2I> _path = new Queue<Vector2I>();
    
    public Pawn (Vector2I startTile) {
        Tile = startTile;
        PreviousTile = startTile;
    }

    public bool IsMoving
    {
        get { return _path.Count > 0 || _stepDuration > 0f; }
    }

    public void SetPath(List<Vector2I> path)
    {
        _path.Clear();

        foreach (Vector2I tile in path)
        {
            _path.Enqueue(tile);
        }
        
    }

    public bool WalkTo(Vector2I tile, Pathfinder pathfinder)
    {
        List<Vector2I> path = pathfinder.FindPath(Tile, tile);
        if (path.Count == 0)
        {
            return false;
        }
        
        SetPath(path);
        return true;
    }

    public bool PickUp(World world, Vector2I tile)
    {
        if (Carrying != null)
        {
            return false;
        }

        ItemStack item = world.Items.Get(tile);
        if (item == null)
        {
            return false;
        }

        Carrying = world.Items.Take(tile, item.Count);
        return true;
    }
    
    public void StartWork(float seconds, Action<float> onWork = null)
    {
        _workRemaining = seconds;
        _onWork = onWork;
    }

    public void Interrupt()
    {
        _path.Clear();
        _workRemaining = 0f;
        _onWork = null;
    }
    
    public bool Drop(World world, Vector2I tile)
    {
        if (Carrying == null)
        {
            return true;
        }

        int left = world.Items.Add(Carrying.Info, Carrying.Count, tile);

        if (left == 0)
        {
            Carrying = null;
            return true;
        }

        Carrying.Count = left;
        return false;

    }
    
    public void DropAll(World world)
    {
        if (Carrying != null && Carrying.Count > 0)
        {
            world.DropNearby(Carrying, Tile);
        }
        Carrying = null;
    } 

    public bool PickUp(World world, Vector2I tile, int max)
    {
        if (Carrying != null)
        {
            return false;
        }

        ItemStack item = world.Items.Get(tile);
        if (item == null)
        {
            return false;
        }

        Carrying = world.Items.Take(tile, Mathf.Min(max, item.Count));
        return true;

    }

    public void Update(float delta, World world)
    {
        
        if (_workRemaining > 0f)
        {
            _workRemaining -= delta;
            _onWork?.Invoke(delta);
            return;
        }
        
        if (_stepDuration == 0f)
        {
            if (!StartNextStep(world))
            {
                return;
            }
        }

        _stepElapsed += delta;

        while (_stepElapsed >= _stepDuration)
        {
            _stepElapsed -= _stepDuration;

            if (!StartNextStep(world))
            {
                PreviousTile = Tile;
                _stepElapsed = 0f;
                _stepDuration = 0f;
                return;
            }
        }
    }

    private bool StartNextStep(World world)
    {
        if (_path.Count == 0 || Speed <= 0f)
        {
            return false;
        }

        Vector2I next = _path.Dequeue();
        bool diagonal = next.X != Tile.X && next.Y != Tile.Y;
        float distance = diagonal ? Mathf.Sqrt2 : 1f;
        _stepDuration = distance * world.GetMoveCost(next) / Speed;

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
