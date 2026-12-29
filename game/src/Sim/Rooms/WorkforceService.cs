using System;
using System.Collections.Generic;
using Godot;
using Remoria.Sim.Pawns;
using Remoria.Sim.Structures;

namespace Remoria.Sim.Rooms;

public class WorkforceService
{
    private readonly StructureGrid _structures;
    private readonly List<Pawn> _pawns;

    public event Action Changed;

    public WorkforceService(StructureGrid structures, List<Pawn> pawns)
    {
        _structures = structures;
        _pawns = pawns;
    }

    public int GetMaxWorkers(Room room)
    {
        float total = 0f;
        Rect2I inside = room.Area.Interior;

        for (int y = inside.Position.Y; y < inside.End.Y; y++)
        {
            for (int x = inside.Position.X; x < inside.End.X; x++)
            {
                Structure structure = _structures.Get(new Vector2I(x, y));
                if (structure != null)
                {
                    total += structure.Info.Workers;
                }
            }
        }

        return Mathf.CeilToInt(total);
    }
    
    public bool HireIdle(Room room)
    {
        foreach (Pawn pawn in _pawns)
        {
            if (pawn.Employer == null)
            {
                return Hire(room, pawn);
            }
        }
        return false;   // nobody free
    }
    
    public void FireLast(Room room)
    {
        if (room.Workplace == null || room.Workplace.Workers.Count == 0)
        {
            return;
        }
        Fire(room.Workplace.Workers[room.Workplace.Workers.Count - 1]);
    }

    public bool Hire(Room room, Pawn pawn)
    {
        if (room.Workplace == null || pawn.Employer != null)
        {
            return false;
        }

        if (room.Workplace.Workers.Count >= GetMaxWorkers(room))
        {
            return false;
        }

        room.Workplace.Add(pawn);
        pawn.Employer = room;
        Changed?.Invoke();
        return true;
    }

    public void Fire(Pawn pawn)
    {
        if (pawn.Employer == null)
        {
            return;
        }

        pawn.Employer.Workplace.Remove(pawn);
        pawn.Employer = null;
        Changed?.Invoke();

    }


}