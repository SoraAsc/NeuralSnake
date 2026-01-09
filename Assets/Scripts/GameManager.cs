using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField][Range(2, 30)] private uint _width, _height;
    [SerializeField] private float _uiSidePadding = 3f; // world units (maybe i will use in the future)
    [SerializeField] private SpriteRenderer _tilePrefab;
    [SerializeField] private Food _foodPrefab;
    [SerializeField] private Transform _gridContainer;
    [SerializeField] private Color _oddColor, _evenColor;

    private GridEnvironment _env;
    public GridEnvironment Env => _env;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _env = new(true, new((int)_width, (int)_height));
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

    public void SpawnFood(GridEnvironment env)
    {
        if(env.CurrentFood != null) Destroy(env.CurrentFood.gameObject);
        env.SetCurrentFood(Instantiate(_foodPrefab));
        env.CurrentFood.Spawn(env);
    }
}
