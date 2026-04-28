using System.Collections.Generic;
using System.Linq;
using NNW.Core.RL;
using UnityEngine;

public class GridEnvironment : IEnvironment<AgentSnake>
{
    public Vector2Int Size;
    public bool Wrap;
    private readonly HashSet<SnakeActor> _snakes = new();
    private readonly Dictionary<Vector2Int, IGridEntity> _cells = new();
    private readonly HashSet<AgentSnake> _ateFoodThisStep = new();
    private readonly Dictionary<AgentSnake, int> _stepsWithoutFood = new();

    public Food CurrentFood { get; private set; }
    private bool _foodNeedsRespawn = false;

    public Transform Container { get; set; }

    public bool IsEnvDone() => (Size.x * Size.y) - 1 <= _cells.Count || _snakes.All(s => !s.IsAlive);
    public bool IsDone(AgentSnake agent) => !agent.IsAlive;

    public GridEnvironment(bool wrap, Vector2Int size, Transform container = null)
    {
        Wrap = wrap;
        Size = size;
        Container = container;
        ResetEnv();
    }

    public void Register(SnakeActor snake) => _snakes.Add(snake);

    public void SetCurrentFood(Food food) => CurrentFood = food;

    public void Step(AgentSnake agent, uint action) => agent.ApplyAction(action);

    public uint GetState(AgentSnake agent) => SnakeStateEncoder.Encode(agent, this);

    public float GetReward(AgentSnake agent)
    {
        if (!agent.IsAlive) return -50f; // Death -50
        float reward = -0.02f; // step penalty

        if (_ateFoodThisStep.Remove(agent)) 
        {
            reward += 20f; 
            _stepsWithoutFood[agent] = 0;
        }
        else
        {
            int steps = _stepsWithoutFood.GetValueOrDefault(agent) + 1;
            _stepsWithoutFood[agent] = steps;

            // Starvation: if the snake is stuck in a loop for too long, it dies
            if (steps > (Size.x * Size.y) * 2) 
            {
                agent.Die(); 
                return -50f; 
            }
        }

        return reward;
    }

    public void ResetEnv()
    {
        _ateFoodThisStep.Clear();
        _stepsWithoutFood.Clear();
        _cells.Clear();
        foreach (var snake in _snakes) snake.ClearSnake();

        _foodNeedsRespawn = false;
        SpawnFood();

        foreach (var snake in _snakes) snake.HandleInit();
    }

    public void SpawnFood()
    {
        if (CurrentFood != null)
        {
            Vacate(CurrentFood.Cell, CurrentFood);
            Object.Destroy(CurrentFood.gameObject);
        }
        CurrentFood = Object.Instantiate(GameManager.Instance.FoodPrefab, Container);
        CurrentFood.Spawn(this);
        _foodNeedsRespawn = false;
    }

    public void NotifyFoodConsumed()
    {
        _foodNeedsRespawn = true;
    }

    public void UpdateFoodIfNeeded()
    {
        if (_foodNeedsRespawn) SpawnFood();
    }

    public void Reset(AgentSnake agent)
    {
        agent.ResetSnake();
        _ateFoodThisStep.Remove(agent);
        _stepsWithoutFood.Remove(agent);

        agent.HandleInit();
    }

    // 0 -> Turn Left, 1 -> Continue, 2 -> Turn Right (relative to current movement)
    public uint GetNumActions() => 3;

    /*
     * Bits Summary (Total 7 bits -> 128 states):
     * [0] Danger Front
     * [1] Danger Left
     * [2] Danger Right
     * [3] Food Front
     * [4] Food Back
     * [5] Food Left
     * [6] Food Right
     */
    public uint GetNumStates() => 1u << 7;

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

    public void Vacate(Vector2Int p, IGridEntity expected = null)
    {
        if (!_cells.TryGetValue(p, out var current)) return;

        if (expected != null && !ReferenceEquals(current, expected)) return;

        _cells.Remove(p);
    }


    public Vector2Int GetCenterCell()
    {
        return new Vector2Int(Size.x / 2, Size.y / 2);
    }

    public Vector2Int GetRandomFreeCell()
    {
        int freeCount = Size.x * Size.y - _cells.Count;
        if (freeCount <= 0) return -Vector2Int.one;

        List<Vector2Int> frees = new();
        foreach (var cell in AllCells())
            if (IsFree(cell)) frees.Add(cell);
        return frees[Random.Range(0, frees.Count)];
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        float originX = -(Size.x - 1) / 2f;
        float originY = -(Size.y - 1) / 2f;

        float x = originX + cell.x;
        float y = originY + cell.y;

        return new Vector3(x, y, -8f);
    }

    public void NotifyFoodEaten(AgentSnake agent) => _ateFoodThisStep.Add(agent);

    private IEnumerable<Vector2Int> AllCells()
    {
        for (int y = 0; y < Size.y; y++)
            for (int x = 0; x < Size.x; x++) yield return new Vector2Int(x, y);
    }

    private float DistanceToFood(AgentSnake agent)
    {
        if (CurrentFood == null) return 0f;
        Vector2Int head = agent.Head;
        return Vector2Int.Distance(head, CurrentFood.Cell);
    }
}

public interface IGridEntity
{
    Vector2Int Cell { get; }
}
