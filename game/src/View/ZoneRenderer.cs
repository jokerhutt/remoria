using Godot;
using System;
using Remoria.Sim;
using Remoria.Sim.Zones;
using Remoria.View;

public partial class ZoneRenderer : Node2D
{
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
                Rect2 rect = new Rect2(tile.X * ViewConstants.TileSize, tile.Y * ViewConstants.TileSize, ViewConstants.TileSize, ViewConstants.TileSize);
                DrawRect(rect, StockpileColor);
            }
        }
    }
}
