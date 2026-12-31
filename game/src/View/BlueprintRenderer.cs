using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Construction;
using Remoria.Sim.Structures;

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
            int built = Mathf.FloorToInt(blueprint.BuildProgress * 4f);

            foreach ((Vector2I offset, Vector2I sprite) in TilesOf(blueprint.Info))
            {
                Vector2 origin = (blueprint.Tile + offset) * ViewConstants.TileSize;
                Vector2 spriteOrigin = sprite * ViewConstants.TileSize;

                // solid quadrants
                for (int i = 0; i < built; i++)
                {
                    Vector2 quad = new Vector2((i % 2) * 8, (i / 2) * 8);
                    Vector2 half = new Vector2(8, 8);
                    DrawTextureRectRegion(Structures, new Rect2(origin + quad, half), new Rect2(spriteOrigin + quad, half), Colors.White);
                }

                // ghost
                Vector2 full = new Vector2(ViewConstants.TileSize, ViewConstants.TileSize);
                DrawTextureRectRegion(Structures, new Rect2(origin, full), new Rect2(spriteOrigin, full), Ghost);
            }

            // 4 delivery dots on the origin tile
            Vector2 dotOrigin = blueprint.Tile * ViewConstants.TileSize;
            int filled = Mathf.FloorToInt(blueprint.DeliveredProgress * 4f);
            for (int i = 0; i < 4; i++)
            {
                Rect2 dot = new Rect2(dotOrigin + new Vector2(2 + i * 3.5f, 13), new Vector2(2, 2));
                DrawRect(dot, i < filled ? DotFull : DotEmpty);
            }
        }
    }
    
    private static List<(Vector2I Offset, Vector2I Sprite)> TilesOf(IBuildable info)
    {
        List<(Vector2I Offset, Vector2I Sprite)> tiles = new List<(Vector2I Offset, Vector2I Sprite)>();
        if (info is StructureInfo structure)
        {
            foreach (StructurePart part in structure.Parts)
            {
                tiles.Add((part.Offset, part.Sprite));
            }
        }
        else
        {
            tiles.Add((Vector2I.Zero, info.Sprite));   // floors: one tile
        }
        return tiles;
    }
}