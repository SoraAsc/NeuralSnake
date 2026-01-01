using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField][Range(5, 20)] private uint _width, _height;
    [SerializeField] private float _uiSidePadding = 3f; // world units (maybe i will use in the future)
    [SerializeField] private SpriteRenderer _tilePrefab;
    [SerializeField] private Transform _gridContainer;
    [SerializeField] private Color _oddColor, _evenColor;

    [Header("Snake Params")]
    [SerializeField] private bool dieOnContactWithWall;

    private GridEnvironment _env;
    public GridEnvironment Env => _env;
    public bool DieOnContactWithWall => dieOnContactWithWall;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _env = new();
        InitializeCameraAndGrid();
    }

    private void InitializeCameraAndGrid()
    {
        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.transform.position = new Vector3(0f, 0f, -10f);

        float gridWidth  = _width + _uiSidePadding * 2f;
        float gridHeight = _height;

        float aspect = Screen.width / Screen.height;
        float gridAspect = gridWidth / gridHeight;

        cam.orthographicSize = gridAspect > aspect ? gridWidth / (2f * aspect) : gridHeight / 2f;

        for (int row = 0; row < _height; row++)
        {
            for (int col = 0; col < _width; col++) GenerateBackgroundTile(row, col);
        }
    }

    private void GenerateBackgroundTile(int row, int col)
    {
        float originX = -(_width - 1) / 2f;
        float originY = -(_height - 1) / 2f;

        float x = originX + col;
        float y = originY + row;

        bool isOdd = (row + col) % 2 != 0;
        SpriteRenderer tileSR = Instantiate(
            _tilePrefab,
            new Vector2(x, y),
            Quaternion.identity,
            _gridContainer
        );
        tileSR.name = $"Tile_{row}x{col}";
        tileSR.transform.localScale = Vector3.one * 0.95f;
        tileSR.color = isOdd ? _oddColor : _evenColor;
    }

    public Vector2Int GetCenterCell()
    {
        return new Vector2Int((int)_width / 2, (int)_height / 2);
    }

    public bool IsInsideCell(Vector2Int c)
    {
        return c.x >= 0 && c.x < _width &&
            c.y >= 0 && c.y < _height;
    }

    public Vector2Int WrapCell(Vector2Int c)
    {
        c.x = (c.x + (int)_width) % (int)_width;
        c.y = (c.y + (int)_height) % (int)_height;
        return c;
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        float originX = -(_width - 1) / 2f;
        float originY = -(_height - 1) / 2f;

        float x = originX + cell.x;
        float y = originY + cell.y;

        return new Vector3(x, y, -8f);
    }
}
