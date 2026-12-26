using Godot;
using Remoria.Sim.Construction;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Jobs;

public enum ConstructStep
{
    GoToSite,
    Build
}

public class ConstructJob : Job
{

    public Vector2I BlueprintTile { get; }
    public override Vector2I Target => BlueprintTile;
    public BuildLayer Layer { get; }
    private ConstructStep _step = ConstructStep.GoToSite;


    public ConstructJob(Vector2I blueprintTile, BuildLayer layer)
    {
        BlueprintTile = blueprintTile;
        Layer = layer;
    }
    
    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {
        Blueprint blueprint = world.Blueprints.Get(BlueprintTile, Layer);
        if (blueprint == null)
        {
            Fail(pawn, world);   // cancelled
            return;
        }

        if (pawn.IsMoving || pawn.IsWorking)
        {
            return;
        }

        if (_step == ConstructStep.GoToSite)
        {
            if (!GoNextTo(pawn, BlueprintTile, world, pathfinder))
            {
                return;
            }

            float remaining = blueprint.Info.BuildTime - blueprint.WorkDone;
            pawn.StartWork(remaining, delta => world.Blueprints.AddWork(BlueprintTile, delta, Layer));
            _step = ConstructStep.Build;
        }
        else if (_step == ConstructStep.Build)
        {
            world.CompleteBlueprint(BlueprintTile, Layer);
            IsDone = true;
        }
    }
    
}