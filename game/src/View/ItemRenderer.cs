using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;

namespace Remoria.View;

public partial class ItemRenderer: TileMapLayer
{

    public void Render(World world)
    {
        Clear();

        for (int y = 0; y < world.Height; y++)
        {
            for (int x = 0; x < world.Width; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                ItemStack itemStack = world.Items.Get(tile);

                if (itemStack != null)
                {
                    SetCell(tile, 0, itemStack.Info.Sprite);
                }
            }
        }
    }
    
}