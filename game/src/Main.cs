using Godot;
using System;
using System.Collections.Generic;
using Remoria.Sim;
using Remoria.Sim.Defs;
using Remoria.Sim.Items;
using Remoria.Sim.Jobs;
using Remoria.Sim.Pathfinding;
using Remoria.Sim.Pawns;
using Remoria.Sim.Structures;
using Remoria.Sim.Zones;
using Remoria.View;

public partial class Main : Node2D
{
    private World _world;
    private Pathfinder _pathfinder;
    private TerrainRenderer _terrain;
    private StructureRenderer _structureRenderer;
    private ItemRenderer _itemRenderer;
    private PawnRenderer _pawnRenderer;
    private ZoneRenderer _zoneRenderer;

    private JobSystem _jobSystem;

    private ResourceListUI _resourceList;

    private float _stepTimer;

    public override void _Process(double delta)
    {
        foreach (Pawn pawn in _world.Pawns)
        {
            pawn.Update((float)delta, _world);
        }
        _jobSystem.Update();
    }

    public override void _Ready()
    {
        
        // Load JSON defs
        DefLoader.LoadAll();
        
        // Init World
        _world = new World(20, 20);

        // Initial Spawn
        _world.SpawnPawn(new Vector2I(_world.Width / 2, _world.Height / 2));
        _world.SpawnPawn(new Vector2I(_world.Width / 2, (_world.Height / 2) + 1));
        
        for (int i = 12; i < 16; i++)
        {
            _world.PlaceStructure(StructureInfo.Get("stone_wall"), new Vector2I(i, 10));
        }

        for (int i = 12; i < 16; i++)
        {
            _world.PlaceStructure(StructureInfo.Get("tree"), new Vector2I(i, 16));
            _world.MarkForHarvest(new Vector2I(i, 16));
        }
        

        _world.AddItem(ItemInfo.Get("grain"), 5, new Vector2I(8, 14));
        _world.AddItem(ItemInfo.Get("grain"), 20, new Vector2I(5, 14));
        _world.AddItem(ItemInfo.Get("grain"), 20, new Vector2I(6, 14));
        _world.AddItem(ItemInfo.Get("grain"), 5, new Vector2I(7, 14));
        _world.AddItem(ItemInfo.Get("grain"), 5, new Vector2I(4, 14));
        _world.AddItem(ItemInfo.Get("wood"), 5, new Vector2I(3, 14));

        
        _world.Stockpiles.Add(new Stockpile(new Rect2I(2, 2, 4, 3)));
        
        // Init Pathfinder
        _pathfinder = new Pathfinder(_world);
        
        // Init Job System
        _jobSystem = new JobSystem(_world, _pathfinder);

        // Init Terrain Render
        _terrain = GetNode<TerrainRenderer>("TerrainLayer");
        _terrain.Render(_world);

        // Init Structure Render
        _structureRenderer = GetNode<StructureRenderer>("StructureLayer");
        _structureRenderer.Render(_world);
        
        // Init Item Render
        _itemRenderer = GetNode<ItemRenderer>("ItemLayer");
        _itemRenderer.Render(_world);

        // Init Pawn Render
        _pawnRenderer = GetNode<PawnRenderer>("Pawns");
        _pawnRenderer.Init(_world);

        _zoneRenderer = GetNode<ZoneRenderer>("ZoneLayer");
        _zoneRenderer.Render(_world);

        _resourceList = GetNode<ResourceListUI>("CanvasLayer/ResourceList");
        _resourceList.Render(_world);

        _world.StructuresChanged += () =>
        {
            _structureRenderer.Render(_world);
        };

        _world.ItemsChanged += () =>
        {
            _itemRenderer.Render(_world);
            _resourceList.Render(_world);
        };

    }
    
    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton mouseButton
            && mouseButton.Pressed
            && mouseButton.ButtonIndex == MouseButton.Left)
        {
            Vector2I target = _terrain.LocalToMap(_terrain.GetLocalMousePosition());
            Pawn pawn = _world.Pawns[0];

            List<Vector2I> path = _pathfinder.FindPath(pawn.Tile, target);
            GD.Print($"from {pawn.Tile} to {target}: {string.Join(" ", path)}");

            pawn.SetPath(path);
        }
    }
    
}
