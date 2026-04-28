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

        // Danger 1 block away (3 bits)
        bool dangerFront = IsDanger(head + front, env);
        bool dangerLeft  = IsDanger(head + left, env);
        bool dangerRight = IsDanger(head + right, env);

        // Food Direction (4 bits)
        bool foodFront = false, foodBack = false, foodLeft = false, foodRight = false;
        if (env.CurrentFood != null)
        {
            FoodDirection(head, dir, env.CurrentFood.Cell, out foodFront, out foodBack, out foodLeft, out foodRight);
        }

        uint state = 0;
        // Bits 0-2: Danger (F, L, R)
        state |= (dangerFront ? 1u : 0u) << 0;
        state |= (dangerLeft  ? 1u : 0u) << 1;
        state |= (dangerRight ? 1u : 0u) << 2;

        // Bits 3-6: Food (F, B, L, R)
        state |= (foodFront ? 1u : 0u) << 3;
        state |= (foodBack  ? 1u : 0u) << 4;
        state |= (foodLeft  ? 1u : 0u) << 5;
        state |= (foodRight ? 1u : 0u) << 6;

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

    private static void FoodDirection(Vector2Int head, Vector2Int dir, Vector2Int food, out bool front, out bool back, out bool left, out bool right)
    {
        Vector2Int toFood = food - head;
        front = Dot(toFood, dir) > 0;
        back = Dot(toFood, -dir) > 0;
        Vector2Int l = new(-dir.y, dir.x);
        Vector2Int r = new(dir.y, -dir.x);
        left = Dot(toFood, l) > 0;
        right = Dot(toFood, r) > 0;
    }

    private static int Dot(Vector2Int a, Vector2Int b) => a.x * b.x + a.y * b.y;
}
