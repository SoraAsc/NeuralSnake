using UnityEngine;

public static class SnakeStateEncoder
{
    public static uint Encode(SnakeActor snake, GridEnvironment env)
    {
        Vector2Int head = snake.Head;
        Vector2Int dir = snake.CurrentDirection == Vector2Int.zero
            ? Vector2Int.right
            : snake.CurrentDirection;

        Vector2Int front = dir;
        Vector2Int left  = new(-dir.y, dir.x);
        Vector2Int right = new(dir.y, -dir.x);

        bool dangerFront = IsDanger(head + front, env);
        bool dangerLeft  = IsDanger(head + left, env);
        bool dangerRight = IsDanger(head + right, env);

        bool foodFront = false, foodBack = false, foodLeft = false, foodRight = false;
        bool foodCloserFront = false, foodCloserLeft = false, foodCloserRight = false;

        if (env.CurrentFood != null)
        {
            FoodDirection(head, dir, env.CurrentFood.Cell, out foodFront, out foodBack, out foodLeft, out foodRight);
            FoodCloser(head, dir, env.CurrentFood.Cell, env, out foodCloserFront, out foodCloserLeft, out foodCloserRight);
        }

        uint state = 0;

        state |= (dangerFront ? 1u : 0u) << 0;
        state |= (dangerLeft  ? 1u : 0u) << 1;
        state |= (dangerRight ? 1u : 0u) << 2;

        state |= (foodFront ? 1u : 0u) << 3;
        state |= (foodBack  ? 1u : 0u) << 4;
        state |= (foodLeft  ? 1u : 0u) << 5;
        state |= (foodRight ? 1u : 0u) << 6;

        state |= (foodCloserFront ? 1u : 0u) << 7;
        state |= (foodCloserLeft  ? 1u : 0u) << 8;
        state |= (foodCloserRight ? 1u : 0u) << 9;

        return state;
    }

    // ---------------- Helpers ----------------

    private static bool IsDanger(Vector2Int cell, GridEnvironment env)
    {
        if (!env.Wrap && !env.IsInside(cell)) return true;

        cell = env.Resolve(cell);

        var entity = env.Get(cell);
        return entity is SnakeSegment;
    }

    private static void FoodDirection(
        Vector2Int head,
        Vector2Int dir,
        Vector2Int food,
        out bool front,
        out bool back,
        out bool left,
        out bool right)
    {
        Vector2Int toFood = food - head;

        front = Dot(toFood, dir) > 0;
        back = Dot(toFood, -dir) > 0;

        Vector2Int l = new(-dir.y, dir.x);
        Vector2Int r = new(dir.y, -dir.x);

        left = Dot(toFood, l) > 0;
        right = Dot(toFood, r) > 0;
    }
    
    private static void FoodCloser(
        Vector2Int head,
        Vector2Int dir,
        Vector2Int food,
        GridEnvironment env,
        out bool front,
        out bool left,
        out bool right)
    {
        int curr = Dist(head, food);

        Vector2Int f = env.Resolve(head + dir);
        Vector2Int l = env.Resolve(head + new Vector2Int(-dir.y, dir.x));
        Vector2Int r = env.Resolve(head + new Vector2Int(dir.y, -dir.x));

        front = Dist(f, food) < curr;
        left  = Dist(l, food) < curr;
        right = Dist(r, food) < curr;
    }


    private static int Dot(Vector2Int a, Vector2Int b)
    {
        return a.x * b.x + a.y * b.y;
    }

    private static int Dist(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

}
