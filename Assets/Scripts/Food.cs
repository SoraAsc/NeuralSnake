using UnityEngine;

public class Food : MonoBehaviour, IGridEntity
{
    public GridEnvironment Grid { get; private set; }
    public Vector2Int Cell { get; private set; }

    public void Spawn(GridEnvironment grid)
    {
        Grid = grid;
        Cell = Grid.GetRandomFreeCell();

        Grid.Occupy(Cell, this);
        transform.localPosition = Grid.CellToWorld(Cell);
    }

    public void Consume(SnakeActor snake)
    {
        snake.Grow();
        if (snake is AgentSnake agent) Grid.NotifyFoodEaten(agent);

        Grid.NotifyFoodConsumed();
        Grid.Vacate(Cell, this);
        Destroy(gameObject);
    }
}
