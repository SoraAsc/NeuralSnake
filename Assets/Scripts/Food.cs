using UnityEngine;

public class Food : MonoBehaviour, IGridEntity
{
    public GridEnvironment Grid { get; private set; }
    public Vector2Int Cell { get; private set; }


    public void Spawn(GridEnvironment grid)
    {
        Grid = grid;
        Cell = grid.GetRandomFreeCell();

        grid.Occupy(Cell, this);
        transform.localPosition = grid.CellToWorld(Cell);
    }

    public void Consume(SnakeActor snake)
    {
        Grid.Vacate(Cell);
        snake.Grow();
        GameManager.Instance.SpawnFood(Grid);
        Destroy(gameObject);
    }
}
