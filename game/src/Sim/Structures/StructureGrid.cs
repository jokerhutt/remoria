using System;
using System.Collections.Generic;
using Godot;

namespace Remoria.Sim.Structures;

public class StructureGrid
{
   private readonly int Width, Height;
   private readonly Structure[] _structures;
   public event Action<Vector2I> Changed;

   public StructureGrid(int width, int height)
   {
      Width = width;
      Height = height;
      _structures = new Structure[Width * Height];
   }
   
   public Structure Get(Vector2I tile)
   {
      return _structures[tile.Y * Width + tile.X];
   }
   
   
   public void Place(StructureInfo info, Vector2I tile)
   {
      _structures[tile.Y * Width + tile.X] = new Structure(info, tile);
      Changed?.Invoke(tile);
   }
    
   public void Remove(Vector2I tile)
   {
      _structures[tile.Y * Width + tile.X] = null;
      Changed?.Invoke(tile);
   }
   
}