using System;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Defs;
using Remoria.Sim.Items;
using Remoria.Sim.Jobs;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;
using Remoria.Sim.Zones;
using Remoria.View;
using Remoria.View.Orders;
using Remoria.View.UI;

public partial class Main : Node2D
{

    private float _gameSpeed = 1f;
    
    
    private World _world;
    private Pathfinder _pathfinder;
    
    private TerrainRenderer _terrain;
    private StructureRenderer _structureRenderer;
    private ItemRenderer _itemRenderer;
    private PawnRenderer _pawnRenderer;
    private HarvestMarkRenderer _harvestMarkRenderer;
    private BlueprintRenderer _blueprintRenderer;
    private FloorRenderer _floorRenderer;
    private CrateContentsRenderer _crateContentsRenderer;
    
    private RoomPlanPanel _roomPlanPanel;
    private RoomPlanRenderer _roomPlanRenderer;
    private RoomHoverRenderer _roomHoverRenderer;

    private WarehousePanel _warehousePanel;
    private WorkshopPanel _workshopPanel;
    

    private JobSystem _jobSystem;

    private ToolController _toolController;

    private ResourceListUI _resourceList;

    public void SetGameSpeed(float speed)
    {
        _gameSpeed = speed;
    }
    
    public override void _Process(double delta)
    {
        float simDelta = (float)delta * _gameSpeed;
        
        _world.Clock.Advance(simDelta);

        foreach (Pawn pawn in _world.Pawns)
        {
            pawn.Update(simDelta, _world);
        }
        _jobSystem.Update();
    }

    public override void _Ready()
    {
        
        // Load JSON defs
        DefLoader.LoadAll();
        
        // Init World
        _world = new World(20, 20);

        SpawnInitialEntities();
        
        // Init Pathfinder
        _pathfinder = new Pathfinder(_world);
        
        // Init Job System
        _jobSystem = new JobSystem(_world, _pathfinder);

        // Init Terrain Render
        _terrain = GetNode<TerrainRenderer>("TerrainLayer");
        _terrain.Render(_world);
        
        // Init Floor Render
        _floorRenderer = GetNode<FloorRenderer>("FloorLayer");
        _floorRenderer.Render(_world);

        // Init Structure Render
        _structureRenderer = GetNode<StructureRenderer>("StructureLayer");
        _structureRenderer.Render(_world);
        
        // Init Item Render
        _itemRenderer = GetNode<ItemRenderer>("ItemLayer");
        _itemRenderer.Render(_world);

        // Init Pawn Render
        _pawnRenderer = GetNode<PawnRenderer>("Pawns");
        _pawnRenderer.Init(_world);

        _harvestMarkRenderer = GetNode<HarvestMarkRenderer>("HarvestMarkLayer");
        _harvestMarkRenderer.Render(_world);
        
        _crateContentsRenderer = GetNode<CrateContentsRenderer>("CrateContentsLayer");
        _crateContentsRenderer.Render(_world);
        _world.StorageService.Changed += () => _crateContentsRenderer.Render(_world);

        _blueprintRenderer = GetNode<BlueprintRenderer>("BlueprintLayer");
        _blueprintRenderer.Render(_world);

        _resourceList = GetNode<ResourceListUI>("CanvasLayer/ResourceList");
        _resourceList.Render(_world);
        
        _roomPlanPanel = GetNode<RoomPlanPanel>("CanvasLayer/RoomPlanPanel");
        _roomPlanRenderer = GetNode<RoomPlanRenderer>("RoomPlanLayer");

        _roomHoverRenderer = GetNode<RoomHoverRenderer>("RoomHoverLayer");
        _roomHoverRenderer.Init(_world, _terrain);
        
        _warehousePanel = GetNode<WarehousePanel>("CanvasLayer/WarehousePanel");
        _warehousePanel.Init(_world);

        _workshopPanel = GetNode<WorkshopPanel>("CanvasLayer/WorkshopPanel");
        _workshopPanel.Init(_world);
        
        Action<Room> openRoom = room =>
        {
            if (room.Type.IsWarehouse)
            {
                _warehousePanel.Close();
                _warehousePanel.Open(room);
            }

            if (room.Type.IsWorkshop)
            {
                _warehousePanel.Close();
                _workshopPanel.Open(room);
            }
        };
        
        // Init Tool Controller

        _toolController = GetNode<ToolController>("ToolController");
        _toolController.Init(_world, _terrain, openRoom);
        
        Button selectButton = GetNode<Button>("CanvasLayer/OrderBar/SelectButton");
        selectButton.Pressed += () => _toolController.SetTool(new SelectTool(_world, openRoom));

        Button chopButton = GetNode<Button>("CanvasLayer/OrderBar/ChopButton");
        chopButton.Pressed += () => _toolController.SetTool(new OrderTool(_world, OrderMode.Chop));

        Button cancelButton = GetNode<Button>("CanvasLayer/OrderBar/CancelButton");
        cancelButton.Pressed += () => _toolController.SetTool(new OrderTool(_world, OrderMode.Cancel));
        
        // Settings UI
        SettingsMenu settingsMenu = GetNode<SettingsMenu>("CanvasLayer/SettingsMenu");
        Button settingsButton = GetNode<Button>("CanvasLayer/SpeedBar/SettingsButton");
        settingsButton.Pressed += settingsMenu.Open;
        
        // Room Planner UI
        Button warehouseButton = GetNode<Button>("CanvasLayer/OrderBar/WarehouseButton");
        warehouseButton.Pressed += () =>
        {
            RoomTool tool = new RoomTool(_world, RoomTypeInfo.Get("warehouse"));
            _roomPlanPanel.Attach(tool);
            _roomPlanRenderer.Attach(tool);
            _toolController.SetTool(tool);
            tool.Finished += _toolController.ResetTool;
        };

        Button carpenterButton = GetNode<Button>("CanvasLayer/OrderBar/CarpenterButton");
        carpenterButton.Pressed += () =>
        {
            RoomTool tool = new RoomTool(_world, RoomTypeInfo.Get("carpenter"));
            _roomPlanPanel.Attach(tool);
            _roomPlanRenderer.Attach(tool);
            _toolController.SetTool(tool);
            tool.Finished += _toolController.ResetTool;
        };
        
        GetNode<Button>("CanvasLayer/SpeedBar/PauseButton").Pressed += () => SetGameSpeed(0f);
        GetNode<Button>("CanvasLayer/SpeedBar/Speed1Button").Pressed += () => SetGameSpeed(1f);
        GetNode<Button>("CanvasLayer/SpeedBar/Speed2Button").Pressed += () => SetGameSpeed(2f);
        GetNode<Button>("CanvasLayer/SpeedBar/Speed3Button").Pressed += () => SetGameSpeed(3f);
        GetNode<Button>("CanvasLayer/SpeedBar/Speed6Button").Pressed += () => SetGameSpeed(6f);
        
        // Clock UI
        Label clockLabel = GetNode<Label>("CanvasLayer/SpeedBar/ClockLabel");
        Action updateClock = () => clockLabel.Text = $"Day {_world.Clock.Day}, {_world.Clock.Hour:00}:00";
        updateClock();
        _world.Clock.HourPassed += updateClock;

        // Event Handleres
        
        _world.Floors.Changed += tile => _floorRenderer.Render(_world);
        
        _world.Structures.Changed += tile => _structureRenderer.Render(_world);
        
        _world.StorageService.Changed += () => _resourceList.Render(_world);

        _world.Blueprints.Changed += () => _blueprintRenderer.Render(_world);

        _world.Designations.Changed += () =>
        {
            _harvestMarkRenderer.Render(_world);
        };

        _world.Items.Changed += () =>
        {
            _itemRenderer.Render(_world);
            _resourceList.Render(_world);
        };

    }

    public void SpawnInitialEntities()
    {
        _world.SpawnPawn(new Vector2I(_world.Width / 2, _world.Height / 2));
        _world.SpawnPawn(new Vector2I(_world.Width / 2, (_world.Height / 2) + 1));
        
        for (int i = 12; i < 16; i++)
        {
            for (int j = 13; j < 19; j++)
            {
                _world.Structures.Place(StructureInfo.Get("tree"), new Vector2I(i, j));
            }
        }
        
        _world.Items.Add(ItemInfo.Get("grain"), 40, new Vector2I(5, 14));
        _world.Items.Add(ItemInfo.Get("grain"), 20, new Vector2I(6, 14));
        _world.Items.Add(ItemInfo.Get("wood"), 40, new Vector2I(3, 13));
        _world.Items.Add(ItemInfo.Get("wood"), 40, new Vector2I(3, 14));
        _world.Items.Add(ItemInfo.Get("stone"), 40, new Vector2I(2, 14));
        _world.Items.Add(ItemInfo.Get("stone"), 40, new Vector2I(2, 13));
        _world.Items.Add(ItemInfo.Get("stone"), 40, new Vector2I(8, 13));
        _world.Items.Add(ItemInfo.Get("stone"), 40, new Vector2I(1, 14));
        
        
        
    }
    
}
