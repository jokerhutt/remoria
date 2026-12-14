using System.Collections.Generic;
using Godot;
using Remoria.Sim;
using Remoria.Sim.Pawns;

namespace Remoria.View;

public partial class PawnRenderer : Node2D
{
    private static readonly Texture2D PawnTexture = GD.Load<Texture2D>("res://assets/sprites/pawn_idle.png");
    private World _world;
    private readonly Dictionary<Pawn, PawnView> _views = new Dictionary<Pawn, PawnView>();
    
    public void Init(World world) { _world = world; }

    public override void _Process(double delta)
    {
        if (_world == null) return;
        foreach (Pawn pawn in _world.Pawns)
        {
            if (_views.ContainsKey(pawn)) continue;
            PawnView view = new PawnView();
            view.Texture = PawnTexture;
            view.Vframes = 3;
            view.Pawn = pawn;
            AddChild(view);
            _views.Add(pawn, view);
        }

        foreach (PawnView view in _views.Values)
        {
            view.Sync();
        }
        
    }
}