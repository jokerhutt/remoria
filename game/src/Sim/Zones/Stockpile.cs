using System.Collections.Generic;
using Godot;

namespace Remoria.Sim.Zones;

public class Stockpile
{

    public HashSet<Vector2I> Tiles { get; } = new HashSet<Vector2I>();

    public Stockpile(Rect2I area)
    {
        for (int y = area.Position.Y; y < area.End.Y; y++)
        {
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                Tiles.Add(new Vector2I(x, y));
            }
        }
    }

    public bool Contains(Vector2I tile)
    {
        return Tiles.Contains(tile);
    }

}