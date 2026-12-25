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
    private Vector2I? _standTile;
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
            pawn.Interrupt();   // ! blueprint cancelled
            IsDone = true;
            return;
        }

        if (pawn.IsMoving || pawn.IsWorking)
        {
            return;
        }

        if (_step == ConstructStep.GoToSite)
        {
            _standTile ??= world.FindStandTile(BlueprintTile);

            if (_standTile == null)
            {
                IsDone = true;   // ! no free tile next to it
                return;
            }

            if (pawn.Tile != _standTile.Value)
            {
                if (!pawn.WalkTo(_standTile.Value, pathfinder))
                {
                    IsDone = true;   // ! can't reach it
                }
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