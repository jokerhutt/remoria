using Godot;
using Remoria.Sim;

namespace Remoria.View.Orders;

public interface ITool
{
   void OnClick(Vector2I tile);
   void OnDragEnd(Rect2I area);
   void Exit() { }
}