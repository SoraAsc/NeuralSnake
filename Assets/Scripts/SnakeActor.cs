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
    public Vector2Int CurrentDirection => _moveDir;
    public Vector2Int Head => _body[0];

    protected virtual void OnEnable() => TickManager.OnTick += HandleMovement;
    protected virtual void OnDisable() => TickManager.OnTick -= HandleMovement;
    private void Start() => Initialize();

    protected virtual void Initialize()
    {
        HandleInit();
        GameManager.Instance.Env.Register(this);
    }

    public void HandleInit()
    {
        _isAlive = true;
        _tempMoveDir = _moveDir = Vector2Int.zero;

        _body = new();
        _renderers = new();
        _deathRenderes = new();

        Vector2Int startCell = GameManager.Instance.Env.GetRandomFreeCell();

        _body.Add(startCell);
        SpriteRenderer headSR = transform.GetChild(0).GetComponent<SpriteRenderer>();
        headSR.transform.localScale = Vector3.one * 0.9f;
        headSR.color = headColor;
        _renderers.Add(headSR);
        GameManager.Instance.Env.Occupy(startCell, new SnakeSegment(this, startCell));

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
            var e = GameManager.Instance.Env.Get(cell);
            if (e is SnakeSegment seg && seg.Owner == this) GameManager.Instance.Env.Vacate(cell);
        }
        ClearSnake();
    }

    public void ClearSnake()
    {
        for (int i = _renderers.Count - 1; i > 0 ; i--) Destroy(_renderers[i].gameObject);
        for (int i = _deathRenderes.Count - 1; i >= 0 ; i--) Destroy(_deathRenderes[i].gameObject);
        _body.Clear();
        _renderers.Clear();
        _deathRenderes.Clear();
        _tempMoveDir = _moveDir = Vector2Int.zero;
        _pendingGrow = 0;
        _isAlive = false;
    }

    private void HandleMovement()
    {
        _moveDir = _tempMoveDir;
        if (!_isAlive || _moveDir == Vector2Int.zero) return;
        Vector2Int next = _body[0] + _moveDir;
        next = GameManager.Instance.Env.Resolve(next);

        if (!GameManager.Instance.Env.IsInside(next) && !GameManager.Instance.Env.Wrap)
        {
            Die(next);
            return;
        }

        var hit = GameManager.Instance.Env.Get(next);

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
        GameManager.Instance.Env.Occupy(next, new SnakeSegment(this, next));

        if (_pendingGrow > 0)
        {
            _pendingGrow--;
            AddVisualSegment();
        }
        else
        {
            Vector2Int tail = _body[^1];
            var entity = GameManager.Instance.Env.Get(tail);
            _body.RemoveAt(_body.Count - 1);
            if(entity is SnakeSegment seg && seg.Owner == this) GameManager.Instance.Env.Vacate(tail);
        }

        UpdateVisual();
    }
    
    protected void UpdateVisual()
    {
        for (int i = 0; i < _body.Count; i++)
            _renderers[i].transform.localPosition = GameManager.Instance.Env.CellToWorld(_body[i]);
    }

    private void Die(Vector2Int cell)
    {
        _isAlive = false;
        _moveDir = Vector2Int.zero;
        SpawnDeathTile(cell);
        SpawnDeathTile(_body[0]);
    }

    // For now just to indicate
    private void SpawnDeathTile(Vector2Int cell)
    {
        SpriteRenderer tileSR = Instantiate(
            _tilePrefab,
            GameManager.Instance.Env.CellToWorld(cell),
            Quaternion.identity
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
