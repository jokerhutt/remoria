using Godot;
using Remoria.Sim;
using Remoria.Sim.Floors;

namespace Remoria.View;

public partial class FloorRenderer : TileMapLayer
{
    public void Render(World world)
    {
        Clear();

        for (int y = 0; y < world.Height; y++)
        {
            for (int x = 0; x < world.Width; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                FloorInfo floor = world.Floors.Get(tile);

                if (floor != null)
                {
                    SetCell(tile, 0, floor.Sprite);
                }
            }
        }
    }
}