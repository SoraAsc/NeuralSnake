using System.Collections.Generic;
using NNW.Core.RL;
using UnityEngine;
public class GridEnvironment : IEnvironment
{
    public Vector2Int Size;
    public bool Wrap;
    private readonly Dictionary<Vector2Int, IGridEntity> _cells = new();

    public GridEnvironment(bool wrap, Vector2Int size)
    {
        Wrap = wrap;
        Size = size;
        Reset();
    }

    public float GetReward()
    {
        // Eat Food +1
        // Death -10
        // -0.01 for each step
        // +0.1 Approach Food
        // -0.1 Run of the food
        throw new System.NotImplementedException();
    }

    public uint GetState()
    {
        throw new System.NotImplementedException();
    }

    public bool IsDone()
    {
        throw new System.NotImplementedException();
    }

    public uint Reset()
    {
        GameManager.Instance.SpawnFood(this);
        return 0;
    }

    public bool Step(uint action)
    {
        return false;
    }

    // 0 -> Turn Left, 1 -> Continue, 2 -> Turn Right (relative to current movement)
    public uint GetNumActions() => 3;

    // Danger Left/Right/Front
    // Food Left/Right/Front
    public uint GetNumStates() => 2 ^ 6; // 2 signal for each of these states
    
    //----------------- Custom -----------------//
    public bool IsInside(Vector2Int p) => p.x >= 0 && p.y >= 0 && p.x < Size.x && p.y < Size.y;

    public Vector2Int Resolve(Vector2Int p)
    {
        if (!Wrap) return p;

        return new Vector2Int(
            (p.x + Size.x) % Size.x,
            (p.y + Size.y) % Size.y
        );
    }

    public bool IsFree(Vector2Int p) => !_cells.ContainsKey(p);

    public IGridEntity Get(Vector2Int p) => _cells.TryGetValue(p, out var e) ? e : null;

    public void Occupy(Vector2Int p, IGridEntity e) => _cells[p] = e;

    public void Vacate(Vector2Int p) => _cells.Remove(p);

    public Vector2Int GetCenterCell()
    {
        return new Vector2Int(Size.x / 2, Size.y / 2);
    }

    public Vector2Int GetRandomFreeCell()
    {
        int freeCount = Size.x * Size.y - _cells.Count;
        if (freeCount <= 0) return -Vector2Int.one;

        int index = Random.Range(0, freeCount);

        foreach (var cell in AllCells())
        {
            if (IsFree(cell))
            {
                if (index-- == 0) return cell;
            }
        }
        return -Vector2Int.one;
    }

    IEnumerable<Vector2Int> AllCells()
    {
        for (int y = 0; y < Size.y; y++)
            for (int x = 0; x < Size.x; x++) yield return new Vector2Int(x, y);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        float originX = -(Size.x - 1) / 2f;
        float originY = -(Size.y - 1) / 2f;

        float x = originX + cell.x;
        float y = originY + cell.y;

        return new Vector3(x, y, -8f);
    }
}

public interface IGridEntity
{
    Vector2Int Cell { get; }
}