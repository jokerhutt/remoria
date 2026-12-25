using Godot;
using Remoria.Sim;
using Remoria.Sim.Construction;

namespace Remoria.View;

public partial class BlueprintRenderer : Node2D
{
    [Export] public Texture2D Structures;   // drag structures.png in


    private static readonly Color Ghost = new Color(1f, 1f, 1f, 0.35f);
    private static readonly Color DotFull = new Color(1f, 1f, 1f, 0.95f);
    private static readonly Color DotEmpty = new Color(0f, 0f, 0f, 0.5f);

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

        foreach (Blueprint blueprint in _world.Blueprints.All)
        {
            Vector2 origin = blueprint.Tile * ViewConstants.TileSize;
            
            // solid quadrants: top-left, top-right, bottom-left, bottom-right
            int built = Mathf.FloorToInt(blueprint.BuildProgress * 4f);
            for (int i = 0; i < built; i++)
            {
                Vector2 offset = new Vector2((i % 2) * 8, (i / 2) * 8);
                Vector2 half = new Vector2(8, 8);
                Rect2 quadDest = new Rect2(origin + offset, half);
                Rect2 quadSource = new Rect2(blueprint.Info.Sprite * ViewConstants.TileSize + offset, half);
                DrawTextureRectRegion(Structures, quadDest, quadSource, Colors.White);
            }

            // ghost sprite
            Rect2 dest = new Rect2(origin, new Vector2(ViewConstants.TileSize, ViewConstants.TileSize));
            Rect2 source = new Rect2(blueprint.Info.Sprite * ViewConstants.TileSize, new Vector2(ViewConstants.TileSize, ViewConstants.TileSize));
            DrawTextureRectRegion(Structures, dest, source, Ghost);

            // 4 delivery dots along the bottom
            int filled = Mathf.FloorToInt(blueprint.DeliveredProgress * 4f);
            for (int i = 0; i < 4; i++)
            {
                Rect2 dot = new Rect2(origin + new Vector2(2 + i * 3.5f, 13), new Vector2(2, 2));
                DrawRect(dot, i < filled ? DotFull : DotEmpty);
            }
        }
    }
}