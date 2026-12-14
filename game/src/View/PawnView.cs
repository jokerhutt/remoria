using Godot;
using Remoria.Sim;
using Remoria.Sim.Pawns;

namespace Remoria.View;

public partial class PawnView : Sprite2D
{
    private const int TileSize = 16;

    // Which frame in the sheet is which, counted from 0.
    // Change these to match the order in your sprite sheet.
    private const int TowardsFrame = 0;
    private const int AwayFrame = 1;
    private const int SideFrame = 2;

    public Pawn Pawn { get; set; }

    public override void _Process(double delta)
    {
        if (Pawn == null)
        {
            return;
        }

        UpdatePosition();
        UpdateFrame();
    }

    private void UpdatePosition()
    {
        float x = Pawn.Tile.X * TileSize + TileSize / 2f;
        float y = Pawn.Tile.Y * TileSize + TileSize / 2f;
        Position = new Vector2(x, y);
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