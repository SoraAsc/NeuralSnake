using System.Collections.Generic;
using UnityEngine;
public abstract class SnakeActor : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _tilePrefab;
    protected List<Vector2Int> _body;
    protected List<SpriteRenderer> _renderers, _deathRenderes;
    [SerializeField] protected Vector2Int _moveDir;
    protected Vector2Int _tempMoveDir; // used to prevent more than one input, before the movement update
    [SerializeField] private Color headColor, bodyColor;

    protected bool _isAlive = true;
    protected int _pendingGrow = 0;

    public bool IsAlive => _isAlive;
    public bool IsPaused { get; set; } = false;
    public Vector2Int CurrentDirection => _moveDir;
    public Vector2Int Head => _body[0];
    public GridEnvironment Env { get; set; }
    public IReadOnlyList<Vector2Int> GetBody() => _body;

    protected virtual void OnEnable() => TickManager.OnTick += HandleMovement;
    protected virtual void OnDisable() => TickManager.OnTick -= HandleMovement;

    public void InitializeFromManager() => Initialize();

    protected virtual void Initialize()
    {
        Env ??= GameManager.Instance.Env;
        HandleInit();
        Env.Register(this);
    }

    public void HandleInit()
    {
        _isAlive = true;
        IsPaused = false;
        _tempMoveDir = _moveDir = Vector2Int.zero;

        _body = new();
        _renderers = new();
        _deathRenderes = new();

        Vector2Int startCell = Env.GetRandomFreeCell();

        _body.Add(startCell);
        SpriteRenderer headSR = transform.GetChild(0).GetComponent<SpriteRenderer>();
        headSR.transform.localScale = Vector3.one * 0.9f;
        headSR.color = headColor;
        _renderers.Add(headSR);
        Env.Occupy(startCell, new SnakeSegment(this, startCell));

        UpdateVisual();
    }

    public void Grow(int amount = 1)
    {
        _pendingGrow += amount;
    }

    public void ResetSnake()
    {
        foreach (var cell in _body)
        {
            var e = Env.Get(cell);
            if (e is SnakeSegment seg && seg.Owner == this) Env.Vacate(cell);
        }
        ClearSnake();
    }

    public void ClearSnake()
    {
        for (int i = _renderers.Count - 1; i > 0 ; i--) if(_renderers[i] != null) Destroy(_renderers[i].gameObject);
        for (int i = _deathRenderes.Count - 1; i >= 0 ; i--) if(_deathRenderes[i] != null) Destroy(_deathRenderes[i].gameObject);
        _body.Clear();
        _renderers.Clear();
        _deathRenderes.Clear();
        _tempMoveDir = _moveDir = Vector2Int.zero;
        _pendingGrow = 0;
        _isAlive = false;
        IsPaused = false;
    }

    private void HandleMovement()
    {
        if (IsPaused) return;

        _moveDir = _tempMoveDir;
        if (!_isAlive || _moveDir == Vector2Int.zero) return;
        Vector2Int next = _body[0] + _moveDir;
        next = Env.Resolve(next);

        if (!Env.IsInside(next) && !Env.Wrap)
        {
            Die(next);
            return;
        }

        var hit = Env.Get(next);

        if (hit != null)
        {
            if (hit is Food food) food.Consume(this);
            else if (hit is SnakeSegment seg)
            {
                if (seg.Owner == this && next == _body[^1])
                {
                    if (_pendingGrow > 0)
                    {
                        Die(next);
                        return;
                    }
                }
                else
                {
                    Die(next);
                    return;
                }
            }
        }

        _body.Insert(0, next);
        Env.Occupy(next, new SnakeSegment(this, next));

        if (_pendingGrow > 0)
        {
            _pendingGrow--;
            AddVisualSegment();
        }
        else
        {
            Vector2Int tail = _body[^1];
            var entity = Env.Get(tail);
            _body.RemoveAt(_body.Count - 1);
            if(entity is SnakeSegment seg && seg.Owner == this) Env.Vacate(tail);
        }

        UpdateVisual();
    }
    
    protected void UpdateVisual()
    {
        for (int i = 0; i < _body.Count; i++)
            _renderers[i].transform.localPosition = Env.CellToWorld(_body[i]);
    }

    public void Die(Vector2Int cell = default)
    {
        if (!_isAlive) return;
        _isAlive = false;
        _moveDir = Vector2Int.zero;
        if (cell == default && _body.Count > 0) cell = _body[0];
        SpawnDeathTile(cell);
        if (_body.Count > 0) SpawnDeathTile(_body[0]);
    }

    // For now just to indicate
    private void SpawnDeathTile(Vector2Int cell)
    {
        SpriteRenderer tileSR = Instantiate(
            _tilePrefab,
            Env.CellToWorld(cell),
            Quaternion.identity,
            transform
        );
        tileSR.color = Color.darkBlue;
        tileSR.transform.localScale = Vector3.one * 0.5f;
        _deathRenderes.Add(tileSR);
    }

    private void AddVisualSegment()
    {
        SpriteRenderer sr = Instantiate(_tilePrefab, transform);
        sr.transform.localScale = Vector3.one * 0.8f;
        sr.color = bodyColor;
        _renderers.Add(sr);
    }
}

public sealed class SnakeSegment : IGridEntity
{
    public SnakeActor Owner { get; }
    public Vector2Int Cell { get; }

    public SnakeSegment(SnakeActor owner, Vector2Int cell)
    {
        Owner = owner;
        Cell = cell;
    }
}
