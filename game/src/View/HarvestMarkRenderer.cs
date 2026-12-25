using Godot;
using Remoria.Sim;

namespace Remoria.View.Orders;

public partial class HarvestMarkRenderer : Node2D
{

    [Export] public Texture2D Icons;
    
    private static readonly Rect2 AxeRegion = new Rect2(0, 0, ViewConstants.TileSize, ViewConstants.TileSize);
    private static readonly Color Tint = new Color(1f, 1f, 1f, 0.7f);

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

        foreach (Vector2I tile in _world.Designations.GetHarvestMarks())
        {
            Rect2 rect = new Rect2(tile * ViewConstants.TileSize, new Vector2(ViewConstants.TileSize, ViewConstants.TileSize));
            DrawTextureRectRegion(Icons, rect, AxeRegion, Tint);
        }
    }
}