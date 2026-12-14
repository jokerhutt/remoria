using System.Collections.Generic;
using Godot;
using Remoria.Sim.Pawns;

namespace Remoria.Sim; 

public class World
{
    public readonly int Width, Height;
    private readonly Terrain[] _terrain;
    public List<Pawn> Pawns { get; } = new List<Pawn>();

    public World(int width, int height)
    {
        Width = width; Height = height;
        _terrain = new Terrain[width * height];
    }

    public Pawn SpawnPawn(Vector2I tile)
    {
        Pawn pawn = new Pawn(tile);
        Pawns.Add(pawn);
        return pawn;
    }
    
    public bool IsWalkable(Vector2I tile)
    {
        Terrain terrain = GetTerrain(tile.X, tile.Y);
        
        //TODO update 
        return terrain == Terrain.Grass;
    }

    public float GetMoveCost(Vector2I tile)
    {
        Terrain terrain = GetTerrain(tile.X, tile.Y);

        switch (terrain)
        {
            case Terrain.Grass: return 1.5f;
            default: return 1.5f;
        }
        
    }

    public Terrain GetTerrain(int x, int y) => _terrain[y * Width + x];
}