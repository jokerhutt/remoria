using Godot;

namespace Remoria.View;

public partial class CameraController : Camera2D
{
    private float _panSpeed = 500f;

    public override void _Ready()
    {
        TileMapLayer map = GetNode<TileMapLayer>("../TerrainLayer");
        Vector2 centerPx = GetMapCenterPx(map);
        Position = map.ToGlobal(centerPx);
    }

    private Vector2 GetMapCenterPx(TileMapLayer map)
    {
        Rect2I cells = map.GetUsedRect();
        Vector2 tileSize = new Vector2I(ViewConstants.TileSize, ViewConstants.TileSize); 
        return((Vector2)cells.Position + (Vector2)cells.Size / 2) * tileSize;
    }

    public override void _Process(double delta)
    {
        Vector2 direction = Vector2.Zero;

        if (Input.IsKeyPressed(Key.W))
        {
            direction.Y -= 1;
        }
        if (Input.IsKeyPressed(Key.S))
        {
            direction.Y += 1;
        }
        if (Input.IsKeyPressed(Key.A))
        {
            direction.X -= 1;
        }
        if (Input.IsKeyPressed(Key.D))
        {
            direction.X += 1;
        }

        Position += direction * _panSpeed * (float)delta;
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton mouseButton && mouseButton.Pressed)
        {
            if (mouseButton.ButtonIndex == MouseButton.WheelUp)
            {
                Zoom = Zoom + new Vector2(1, 1);
            }
            if (mouseButton.ButtonIndex == MouseButton.WheelDown && Zoom.X > 1)
            {
                Zoom = Zoom - new Vector2(1, 1);
            }
        }
    }
}