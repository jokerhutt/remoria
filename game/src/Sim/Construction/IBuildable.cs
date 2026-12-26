using System.Collections.Generic;
using Godot;
using Remoria.Sim.Items;

namespace Remoria.Sim.Construction;

public enum BuildLayer
{
    Floor,
    Structure
}

public interface IBuildable
{
    string Id { get; }
    Vector2I Sprite { get; }
    Dictionary<ItemInfo, int> Cost { get; }
    float BuildTime { get; }
    BuildLayer Layer { get; }
}