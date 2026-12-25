using Godot;
using System;
using Remoria.Sim;
using Remoria.Sim.Zones;

public partial class ZoneRenderer : Node2D
{
    private const int TileSize = 16;
    private static readonly Color StockpileColor = new Color(1f, 0f, 0f, 0.35f);

    private World _world;

    public void Render(World world)
    {
        _world = world;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_world == null)
        {
            return;
        }

        foreach (Stockpile stockpile in _world.StorageService.Stockpiles)
        {
            foreach (Vector2I tile in stockpile.Tiles)
            {
                Rect2 rect = new Rect2(tile.X * TileSize, tile.Y * TileSize, TileSize, TileSize);
                DrawRect(rect, StockpileColor);
            }
        }
    }
}
