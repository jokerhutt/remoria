using Godot;
using Remoria.Sim;
using Remoria.Sim.Structures;

namespace Remoria.View;

public partial class StructureRenderer : TileMapLayer
{
    public void Render(World world)
    {
        Clear();

        for (int y = 0; y < world.Height; y++)
        {
            for (int x = 0; x < world.Width; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                Structure structure = world.Structures.Get(tile);

                if (structure != null)
                {
                    StructurePart part = structure.PartAt(tile);
                    SetCell(tile, 0, part != null ? part.Sprite : structure.Info.Sprite);
                }
            }
        }
    }
}