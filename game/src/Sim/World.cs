namespace Remoria.Sim; 

public class World
{
    public readonly int Width, Height;
    private readonly Terrain[] _terrain;

    public World(int width, int height)
    {
        Width = width; Height = height;
        _terrain = new Terrain[width * height];
    }

    public Terrain GetTerrain(int x, int y) => _terrain[y * Width + x];
}