using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Items;

namespace Remoria.View;

public partial class CrateContentsRenderer : Node2D
{
    [Export] public Texture2D Items;   // drag items.png in

    private static readonly Color BarBack = new Color(0f, 0f, 0f, 0.5f);
    private static readonly Color BarFill = new Color(1f, 1f, 1f, 0.9f);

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

        int size = ViewConstants.TileSize;

        foreach (KeyValuePair<Vector2I, ItemStack> pair in _world.StorageService.AllCrateContents)
        {
            Vector2 origin = pair.Key * size;

            // the item's sprite on the crate
            Rect2 dest = new Rect2(origin, new Vector2(size, size));
            Rect2 source = new Rect2(pair.Value.Info.Sprite * size, new Vector2(size, size));
            DrawTextureRectRegion(Items, dest, source);

            // fill bar along the top: how full the crate is
            float fill = (float)pair.Value.Count / _world.StorageService.GetCapacity(pair.Key);
            DrawRect(new Rect2(origin + new Vector2(3, 1), new Vector2(10, 1)), BarBack);
            DrawRect(new Rect2(origin + new Vector2(3, 1), new Vector2(10 * fill, 1)), BarFill);
        }
        
        // dropoff tiles
        for (int y = 0; y < _world.Height; y++)
        {
            for (int x = 0; x < _world.Width; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                ItemStack stack = _world.Structures.GetDropoffContents(tile);
                if (stack == null)
                {
                    continue;
                }

                Rect2 dest = new Rect2(tile * size, new Vector2(size, size));
                Rect2 source = new Rect2(stack.Info.Sprite * size, new Vector2(size, size));
                DrawTextureRectRegion(Items, dest, source);
            }
        }
    }
}