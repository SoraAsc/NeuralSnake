using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField][Range(2, 50)] private uint _width = 10, _height = 10;
    [SerializeField] private float _simulationSpacing = 20f;
    [SerializeField] private SpriteRenderer _tilePrefab;
    [SerializeField] private Food _foodPrefab;
    public Food FoodPrefab => _foodPrefab;
    [SerializeField] private AgentSnake _snakePrefab;
    [SerializeField] private Transform _simulationsContainer;
    [SerializeField] private Color _oddColor, _evenColor;

    private readonly List<SimulationInstance> _simulations = new();
    public List<SimulationInstance> Simulations => _simulations;

    public GridEnvironment Env => _simulations.Count > 0 ? _simulations[0].Env : null;

    private int _focusedSimulationIndex = -1;

    public class SimulationInstance
    {
        public GridEnvironment Env;
        public AgentSnake Snake;
        public Transform Container;
        public Vector3 Offset;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (_simulationsContainer == null)
            _simulationsContainer = new GameObject("Simulations").transform;

        NNW.Core.NativeLibrary.Initialize();
        
        StartCoroutine(InitializeSimulations());
    }

    private System.Collections.IEnumerator InitializeSimulations()
    {
        // Wait until the native library is ready before creating any simulation
        yield return new WaitUntil(() => NNW.Core.NativeLibrary.IsReady());
        
        CreateSimulation();
        FocusSimulation(0);
    }

    public int CreateSimulation()
    {
        int index = _simulations.Count;
        GameObject simGo = new($"Simulation_{index}");
        simGo.transform.SetParent(_simulationsContainer);
        
        GridEnvironment env = new(true, new((int)_width, (int)_height))
        {
            Container = simGo.transform
        };

        SimulationInstance sim = new()
        {
            Env = env,
            Container = simGo.transform
        };

        _simulations.Add(sim);

        GenerateBackground(sim);

        // Instantiate and ensure Env is set before snake's internal initialization
        AgentSnake snake = Instantiate(_snakePrefab, Vector3.zero, Quaternion.identity, simGo.transform);
        snake.SimulationIndex = index;
        snake.Env = env;
        snake.InitializeFromManager();
        
        sim.Snake = snake;

        UpdateSimulationsLayout();
        
        env.SpawnFood(); // Ensure food is spawned for the new environment

        // Notify WebInterface (which will notify JS)
        WebInterface.Instance?.NotifySimulationCreated(index);

        return index;
    }

    public void RemoveSimulation(int index)
    {
        // Don't remove the first simulation
        if (index <= 0 || index >= _simulations.Count) return;

        SimulationInstance sim = _simulations[index];
        Destroy(sim.Container.gameObject);
        _simulations.RemoveAt(index);

        UpdateSimulationsLayout();

        WebInterface.Instance?.NotifySimulationRemoved(index); // Notify JS
        
        UpdateCamera(); // Update layout/camera if needed
    }

    private void UpdateSimulationsLayout()
    {
        int count = _simulations.Count;
        int cols = Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(count)));

        for (int i = 0; i < count; i++)
        {
            var sim = _simulations[i];
            sim.Snake.SimulationIndex = i;
            
            Vector3 offset = new((i % cols) * _simulationSpacing, -(i / cols) * _simulationSpacing, 0);
            sim.Offset = offset;
            sim.Container.position = offset;
        }
    }

    private void GenerateBackground(SimulationInstance sim)
    {
        for (int row = 0; row < _height; row++)
        {
            for (int col = 0; col < _width; col++)
            {
                GenerateBackgroundTile(sim, row, col);
            }
        }
    }

    private void GenerateBackgroundTile(SimulationInstance sim, int row, int col)
    {
        float originX = -(_width - 1) / 2f;
        float originY = -(_height - 1) / 2f;

        float x = originX + col;
        float y = originY + row;

        bool isOdd = (row + col) % 2 != 0;
        SpriteRenderer tileSR = Instantiate(
            _tilePrefab,
            sim.Container
        );
        tileSR.transform.localPosition = new Vector3(x, y, 0);
        tileSR.name = $"Tile_{row}x{col}";
        tileSR.transform.localScale = Vector3.one * 0.95f;
        tileSR.color = isOdd ? _oddColor : _evenColor;
    }

    public void SetGridSize(uint width, uint height)
    {
        _width = width;
        _height = height;
        ResetSimulation(-1);
    }

    public void ResetSimulation(int index)
    {
        if (index == -1)
        {
            for (int i = 0; i < _simulations.Count; i++)
            {
                PerformFullReset(i);
            }
        }
        else if (index >= 0 && index < _simulations.Count)
        {
            PerformFullReset(index);
        }
        
        UpdateCamera();
    }

    private void PerformFullReset(int index)
    {
        SimulationInstance sim = _simulations[index];

        // Destroy old visual tiles
        List<Transform> toDestroy = new();
        foreach (Transform child in sim.Container)
        {
            if (child.name.StartsWith("Tile_")) toDestroy.Add(child);
        }
        foreach (var t in toDestroy) Destroy(t.gameObject);

        sim.Env = new GridEnvironment(true, new((int)_width, (int)_height))
        {
            Container = sim.Container
        };
        sim.Snake.Env = sim.Env;
        sim.Snake.ResetBestStats();
        sim.Env.Register(sim.Snake); // Register snake to the new environment
        GenerateBackground(sim);
        sim.Env.ResetEnv();
    }

    public void SetSimulationPaused(int index, bool paused)
    {
        if (index == -1)
        {
            TickManager.Instance.SetPaused(paused);
            foreach (var sim in _simulations) sim.Snake.IsPaused = paused;
        }
        else if (index >= 0 && index < _simulations.Count) _simulations[index].Snake.IsPaused = paused;
    }

    public void SetSimulationMode(int index, bool trainingMode)
    {
        if (index == -1)
            foreach (var sim in _simulations) sim.Snake.SetTraining(trainingMode);
        else if (index >= 0 && index < _simulations.Count) 
            _simulations[index].Snake.SetTraining(trainingMode);
    }

    public void FocusSimulation(int index)
    {
        if (index < 0 || index >= _simulations.Count)
        {
            ViewAll();
            return;
        }

        _focusedSimulationIndex = index;
        UpdateCamera();
    }

    public void ViewAll()
    {
        _focusedSimulationIndex = -1;
        UpdateCamera();
    }

    private void UpdateCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (_focusedSimulationIndex >= 0)
        {
            SimulationInstance sim = _simulations[_focusedSimulationIndex];
            cam.transform.position = sim.Offset + new Vector3(0, 0, -10);
            
            float gridWidth = _width + 2f; // some padding
            float gridHeight = _height;
            float aspect = (float)Screen.width / Screen.height;
            cam.orthographicSize = (gridWidth / aspect > gridHeight) ? (gridWidth / aspect) / 2f : gridHeight / 2f;
        }
        else
        {
            // Calculate bounds for all simulations
            if (_simulations.Count == 0) return;

            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;

            foreach (var sim in _simulations)
            {
                minX = Mathf.Min(minX, sim.Offset.x - _width / 2f);
                maxX = Mathf.Max(maxX, sim.Offset.x + _width / 2f);
                minY = Mathf.Min(minY, sim.Offset.y - _height / 2f);
                maxY = Mathf.Max(maxY, sim.Offset.y + _height / 2f);
            }

            float width = maxX - minX + 5f;
            float height = maxY - minY + 5f;
            cam.transform.position = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, -10);

            float aspect = (float)Screen.width / Screen.height;
            cam.orthographicSize = (width / aspect > height) ? (width / aspect) / 2f : height / 2f;
        }
    }
}
