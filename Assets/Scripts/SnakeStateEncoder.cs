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

        bool foodFront = IsFood(head, front, env);
        bool foodLeft  = IsFood(head, left, env);
        bool foodRight = IsFood(head, right, env);

        uint state = 0;

        state |= (dangerFront ? 1u : 0u) << 0;
        state |= (dangerLeft  ? 1u : 0u) << 1;
        state |= (dangerRight ? 1u : 0u) << 2;

        state |= (foodFront ? 1u : 0u) << 3;
        state |= (foodLeft  ? 1u : 0u) << 4;
        state |= (foodRight ? 1u : 0u) << 5;

        return state;
    }

    // ---------------- Helpers ----------------

    private static bool IsDanger(Vector2Int cell, GridEnvironment env)
    {
        cell = env.Resolve(cell);

        if (!env.IsInside(cell) && !env.Wrap) return true;

        var entity = env.Get(cell);

        return entity is SnakeSegment;
    }

    private static bool IsFood(Vector2Int head, Vector2Int dir, GridEnvironment env)
    {
        Vector2Int pos = head;

        for (int i = 0; i < Mathf.Max(env.Size.x, env.Size.y); i++)
        {
            pos += dir;
            pos = env.Resolve(pos);

            if (!env.IsInside(pos)) return false;

            var entity = env.Get(pos);

            if (entity is Food) return true;

            if (entity is SnakeSegment) return false;
        }
        return false;
    }
}
