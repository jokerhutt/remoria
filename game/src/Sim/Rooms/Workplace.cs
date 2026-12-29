using System.Collections.Generic;
using Remoria.Sim.Pawns;

namespace Remoria.Sim.Rooms;

public class Workplace
{
    private readonly List<Pawn> _workers = new List<Pawn>();
    public IReadOnlyList<Pawn> Workers => _workers;


    public void Add(Pawn pawn)
    {
        _workers.Add(pawn);
    }

    public void Remove(Pawn pawn)
    {
        _workers.Remove(pawn);
    }
    
    
    

}