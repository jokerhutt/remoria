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
   
   
   public void Place(StructureInfo info, Vector2I origin)
   {
      Structure structure = new Structure(info, origin);
      foreach (StructurePart part in structure.Parts)
      {
         Vector2I tile = origin + part.Offset;
         _structures[tile.Y * Width + tile.X] = structure;
         Changed?.Invoke(tile);
      }
   }
    
   public void Remove(Vector2I tile)
   {
      Structure structure = Get(tile);
      if (structure == null)
      {
         return;
      }
      foreach (StructurePart part in structure.Parts)
      {
         Vector2I partTile = structure.Origin + part.Offset;
         _structures[partTile.Y * Width + partTile.X] = null;
         Changed?.Invoke(partTile);
      }
   }
   
}