using System;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Rooms;

namespace Remoria.View.Orders;

public partial class ToolController : Node2D
{

    private World _world;
    private TileMapLayer _grid;
    private ITool _defaultTool;
    private ITool _tool;

    private bool _dragging;
    private Vector2I _dragStart;
    private Vector2I _dragEnd;

    public void Init(World world, Pathfinder pathfinder, TileMapLayer grid, Action<Room> onRoomClicked)
    {
        _world = world;
        _grid = grid;
        _defaultTool = new SelectTool(world, pathfinder, onRoomClicked);
        _tool = _defaultTool;
    }

    public void SetTool(ITool tool)
    {
        tool?.Exit();
        _tool = tool;
        _dragging = false;
        QueueRedraw();
    }

    public void ResetTool()
    {
        SetTool(_defaultTool);
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } ||
            inputEvent.IsActionPressed("ui_cancel"))
        {
            ResetTool();
            return;
        }
        
        if (inputEvent is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
        {
            if (mouseButton.Pressed)
            {
                _dragging = true;
                _dragStart = MouseTile();
                _dragEnd = _dragStart;
            }
            else if (_dragging)
            {
                _dragging = false;

                if (_dragStart == _dragEnd)
                {
                    _tool.OnClick(_dragStart);
                }
                else
                {
                    _tool.OnDragEnd(DragRect());
                }
            }
            QueueRedraw();
        }
        else if (inputEvent is InputEventMouseMotion && _dragging)
        {
            _dragEnd = MouseTile();
            QueueRedraw();
        }
        
    }
    
    private Rect2I DragRect()
    {
        Vector2I min = new Vector2I(Mathf.Min(_dragStart.X, _dragEnd.X), Mathf.Min(_dragStart.Y, _dragEnd.Y));
        Vector2I max = new Vector2I(Mathf.Max(_dragStart.X, _dragEnd.X), Mathf.Max(_dragStart.Y, _dragEnd.Y));
        return new Rect2I(min, max - min + Vector2I.One);
    }

    public override void _Draw()
    {
        if (!_dragging)
        {
            return;
        }

        Vector2I tileSize = _grid.TileSet.TileSize;
        Rect2I area = DragRect();
        Rect2 rect = new Rect2(area.Position * tileSize, area.Size * tileSize);

        DrawRect(rect, new Color(1f, 1f, 1f, 0.15f));
        DrawRect(rect, new Color(1f, 1f, 1f, 0.8f), false, 1f);
    }

    private Vector2I MouseTile()
    {
        return _grid.LocalToMap(_grid.GetLocalMousePosition());
    }
    
}