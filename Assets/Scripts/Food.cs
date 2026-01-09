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

        Vector2Int newCell = Grid.GetRandomFreeCell();
        if (newCell == -Vector2Int.one) return;

        MoveTo(newCell);
    }

    private void MoveTo(Vector2Int newCell)
    {
        Grid.Vacate(Cell); // I don't need to use here, but i will use just to indicate...
        Cell = newCell;
        Grid.Occupy(Cell, this);
        transform.localPosition = Grid.CellToWorld(Cell);
    }
}
