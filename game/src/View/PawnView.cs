using Godot;
using Remoria.Sim;
using Remoria.Sim.Pawns;

namespace Remoria.View;

public partial class PawnView : Sprite2D
{
    private const int TowardsFrame = 0;
    private const int AwayFrame = 1;
    private const int SideFrame = 2;

    public Pawn Pawn { get; set; }

    public void Sync()
    {
        if (Pawn == null)
        {
            return;
        }

        Vector2 from = TileToPixel(Pawn.PreviousTile);
        Vector2 to = TileToPixel(Pawn.Tile);
        Position = from.Lerp(to, Pawn.StepProgress);

        UpdateFrame();
    }
    
    private static Vector2 TileToPixel(Vector2I tile)
    {
        return new Vector2(tile.X * ViewConstants.TileSize + ViewConstants.TileSize / 2f, tile.Y * ViewConstants.TileSize + ViewConstants.TileSize / 2f);
    }

    private void UpdateFrame()
    {
        if (Pawn.Facing == Direction.Down)
        {
            Frame = TowardsFrame;
            FlipH = false;
        }
        else if (Pawn.Facing == Direction.Up)
        {
            Frame = AwayFrame;
            FlipH = false;
        }
        else if (Pawn.Facing == Direction.Right)
        {
            Frame = SideFrame;
            FlipH = false;
        }
        else if (Pawn.Facing == Direction.Left)
        {
            Frame = SideFrame;
            FlipH = true;
        }
    }
}