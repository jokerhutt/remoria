using System.Collections.Generic;
using Godot;
using Remoria.Sim.Rooms;
using Remoria.Sim.Structures;
using Remoria.View.Orders;

namespace Remoria.View;

public partial class RoomPlanRenderer : Node2D
{
    [Export] public Texture2D Structures;
    [Export] public Texture2D Floors;

    private static readonly Color Ghost = new Color(1f, 1f, 1f, 0.45f);
    private static readonly Color InsideTint = new Color(0.4f, 0.7f, 1f, 0.15f);

    private RoomTool _tool;

    public void Attach(RoomTool tool)
    {
        _tool = tool;
        _tool.PlanChanged += QueueRedraw;
        QueueRedraw();
    }

    public override void _Draw()
    {
        RoomPlan plan = _tool?.Plan;
        if (plan == null)
        {
            return;
        }

        int size = ViewConstants.TileSize;
        Rect2I interior = plan.Area.Interior;
        DrawRect(new Rect2(interior.Position * size, interior.Size * size), InsideTint);
        
        if (plan.Floor != null)
        {
            Rect2 floorSource = new Rect2(plan.Floor.Sprite * size, new Vector2(size, size));
            for (int y = interior.Position.Y; y < interior.End.Y; y++)
            {
                for (int x = interior.Position.X; x < interior.End.X; x++)
                {
                    Rect2 dest = new Rect2(new Vector2I(x, y) * size, new Vector2(size, size));
                    DrawTextureRectRegion(Floors, dest, floorSource, Ghost);
                }
            }
        }

        Rect2I bounds = plan.Area.Bounds;
        for (int y = bounds.Position.Y; y < bounds.End.Y; y++)
        {
            for (int x = bounds.Position.X; x < bounds.End.X; x++)
            {
                Vector2I tile = new Vector2I(x, y);
                StructureInfo info = null;

                if (plan.Doors.Contains(tile))
                {
                    info = StructureInfo.Get("wooden_door");
                }
                else if (plan.Area.IsWall(tile))
                {
                    info = StructureInfo.Get("stone_wall");
                }
                
                foreach (KeyValuePair<Vector2I, StructureInfo> pair in plan.Furniture)
                {
                    foreach (StructurePart part in pair.Value.Parts)
                    {
                        Rect2 dest = new Rect2((pair.Key + part.Offset) * size, new Vector2(size, size));
                        Rect2 source = new Rect2(part.Sprite * size, new Vector2(size, size));
                        DrawTextureRectRegion(Structures, dest, source, Ghost);
                    }
                }

                if (info != null)
                {
                    Rect2 dest = new Rect2(tile * size, new Vector2(size, size));
                    Rect2 source = new Rect2(info.Sprite * size, new Vector2(size, size));
                    DrawTextureRectRegion(Structures, dest, source, Ghost);
                }
            }
        }
    }
}