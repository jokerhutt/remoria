using Godot;
using System;
using System.Collections.Generic;
using Remoria.Sim;
using Remoria.Sim.Defs;
using Remoria.Sim.Items;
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

    private ResourceListUI _resourceList;

    private float _stepTimer;

    public override void _Process(double delta)
    {
        foreach (Pawn pawn in _world.Pawns)
        {
            pawn.Update((float)delta, _world);
        }

        foreach (Pawn pawn in _world.Pawns)
        {
            if (pawn.Carrying != null && pawn.HaulTarget == pawn.Tile && !pawn.IsMoving)
            {
                _world.AddItem(pawn.Carrying.Info, pawn.Carrying.Count, pawn.Tile);
                pawn.Carrying = null;
                pawn.HaulTarget = null;
                _itemRenderer.Render(_world);
                _resourceList.Render(_world);
            }
        }
    }

    public override void _Ready()
    {
        
        // Load JSON defs
        DefLoader.LoadAll();
        
        // Init World
        _world = new World(20, 20);

        // Initial Spawn
        _world.SpawnPawn(new Vector2I(_world.Width / 2, _world.Height / 2));
        
        for (int i = 10; i < 14; i++)
        {
            _world.PlaceStructure(StructureInfo.Get("stone_wall"), new Vector2I(i, 10));
        }

        _world.AddItem(ItemInfo.Get("grain"), 5, new Vector2I(8, 14));
        
        _world.Stockpiles.Add(new Stockpile(new Rect2I(2, 2, 4, 3)));
        
        // Init Pathfinder
        _pathfinder = new Pathfinder(_world);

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

    }
    
    public override void _UnhandledInput(InputEvent inputEvent)
    {

        if (inputEvent is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.E)
        {
            Pawn pawn = _world.Pawns[0];

            if (pawn.Carrying == null && !pawn.IsMoving)
            {
                ItemStack picked = _world.TakeItem(pawn.Tile, 10);
                if (picked != null)
                {
                    Vector2I? target = _world.FindStockpileTile(picked.Info);
                    if (target != null)
                    {
                        pawn.Carrying = picked;
                        pawn.HaulTarget = target;
                        pawn.SetPath(_pathfinder.FindPath(pawn.Tile, target.Value));
                        _itemRenderer.Render(_world);
                        _resourceList.Render(_world);
                    }
                    else
                    {
                        _world.AddItem(picked.Info, picked.Count, pawn.Tile);
                    }
                }
            }
        }
        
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
