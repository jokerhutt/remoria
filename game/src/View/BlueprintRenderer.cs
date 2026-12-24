using Godot;
using Remoria.Sim;
using Remoria.Sim.Construction;

namespace Remoria.View;

public partial class BlueprintRenderer : TileMapLayer
{

    public void Render(World world)
    {
        Clear();

        foreach (Blueprint blueprint in world.GetBlueprints())
        {
            SetCell(blueprint.Tile, 0, blueprint.Info.Sprite);
        }
    }
    
    
}