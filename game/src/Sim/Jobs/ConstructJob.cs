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
    private ConstructStep _step = ConstructStep.GoToSite;


    public ConstructJob(Vector2I blueprintTile)
    {
        BlueprintTile = blueprintTile;
    }
    
    public override void Update(Pawn pawn, World world, Pathfinder pathfinder)
    {
        Blueprint blueprint = world.Blueprints.Get(BlueprintTile);
        if (blueprint == null)
        {
            Fail(pawn, world);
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
            pawn.StartWork(remaining, delta => world.Blueprints.AddWork(BlueprintTile, delta));
            _step = ConstructStep.Build;
        }
        else if (_step == ConstructStep.Build)
        {
            world.CompleteBlueprint(BlueprintTile);   // pathfinder updates itself via the event
            IsDone = true;
        }
    }
    
}