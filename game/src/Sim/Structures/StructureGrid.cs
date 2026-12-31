using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;

namespace Remoria.Sim.Structures;

public class StructureGrid
{
   private readonly int Width, Height;
   private readonly Structure[] _structures;
   public event Action<Vector2I> Changed;
   public event Action<Vector2I> DropoffChanged;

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
   
   public int PutInDropoff(Vector2I tile, ItemInfo item, int count, int capacity)
   {
      Structure structure = Get(tile);
      if (structure == null)
      {
         return count;
      }
      int left = structure.PutInDropoff(tile, item, count, capacity);
      if (left != count)
      {
         DropoffChanged?.Invoke(tile);
      }
      return left;
   }
   
   public ItemStack GetDropoffContents(Vector2I tile)
   {
      return Get(tile)?.GetDropoff(tile);
   }
   
   public ItemStack TakeFromDropoff(Vector2I tile, int count)
   {
      ItemStack taken = Get(tile)?.TakeFromDropoff(tile, count);
      if (taken != null)
      {
         DropoffChanged?.Invoke(tile);
      }
      return taken;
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