using Godot;
using Remoria.Sim;

namespace Remoria.View;

public partial class TerrainRenderer : TileMapLayer
{
    public override void _Ready()
    {
        var world = new World(100, 100);

        for (int y = 0; y < world.Height; y++)
        {
            for (int x = 0; x < world.Width; x++)
            {
                SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
            }
        }
    }
}