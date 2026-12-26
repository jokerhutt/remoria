using Godot;
using Remoria.Sim.Structures;
using Remoria.View.Orders;

namespace Remoria.View.UI;

public partial class RoomPlanPanel : PanelContainer
{

    private RoomTool _tool;
    private Label _title;
    private HBoxContainer _furnitureRow;
    private Button _constructButton;

    public override void _Ready()
    {
        _title = GetNode<Label>("VBox/Title");
        _furnitureRow = GetNode<HBoxContainer>("VBox/FurnitureRow");
        
        GetNode<Button>("VBox/ResizeRow/WidthMinus").Pressed += () => _tool?.Resize(new Vector2I(-1, 0));
        GetNode<Button>("VBox/ResizeRow/WidthPlus").Pressed += () => _tool?.Resize(new Vector2I(1, 0));
        GetNode<Button>("VBox/ResizeRow/HeightMinus").Pressed += () => _tool?.Resize(new Vector2I(0, -1));
        GetNode<Button>("VBox/ResizeRow/HeightPlus").Pressed += () => _tool?.Resize(new Vector2I(0, 1));
        GetNode<Button>("VBox/DoorButton").Pressed += () => _tool?.SelectDoor();
        _constructButton = GetNode<Button>("VBox/ActionRow/ConstructButton");
        _constructButton.Pressed += () => _tool?.Construct();
        GetNode<Button>("VBox/ActionRow/CancelButton").Pressed += () => _tool?.Cancel();
    }
    
    public void Attach(RoomTool tool)
    {
        _tool = tool;
        _tool.PlanChanged += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        Visible = _tool.Plan != null;
        if (!Visible)
        {
            return;
        }

        _title.Text = _tool.Plan.Type.Id;

        foreach (Node child in _furnitureRow.GetChildren())
        {
            child.QueueFree();
        }
        foreach (StructureInfo furniture in _tool.Plan.Type.Core)
        {
            Button button = new Button { Text = furniture.Id };
            button.Pressed += () => _tool.SelectFurniture(furniture);
            _furnitureRow.AddChild(button);
        }
        
        string problem = _tool.Plan.Problem();
        _constructButton.Disabled = problem != null;
        _constructButton.TooltipText = problem ?? "";
        
    }
    
}