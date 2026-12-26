using System;
using Godot;

namespace Remoria.Sim.Floors;

public class FloorGrid
{
    private readonly int _width;
    private readonly FloorInfo[] _floors;
    public event Action<Vector2I> Changed;

    public FloorGrid(int width, int height)
    {
        _width = width;
        _floors = new FloorInfo[width * height];
    }

    public FloorInfo Get(Vector2I tile)
    {
        return _floors[tile.Y * _width + tile.X];
    }

    public void Place(FloorInfo floor, Vector2I tile)
    {
        _floors[tile.Y * _width + tile.X] = floor;
        Changed?.Invoke(tile);
    }

    public void Remove(Vector2I tile)
    {
        _floors[tile.Y * _width + tile.X] = null;
        Changed?.Invoke(tile);
    }
}