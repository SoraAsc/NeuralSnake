using System.Collections.Generic;
using UnityEngine;

public abstract class SnakeActor : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _tilePrefab;
    protected List<Vector2Int> _body;
    protected List<SpriteRenderer> _renderers;
    [SerializeField] protected Vector2Int _moveDir;
    [SerializeField] private Color headColor, bodyColor;

    protected bool _isAlive = true;

    protected virtual void OnEnable() => TickManager.OnTick += HandleMovement;
    protected virtual void OnDisable() => TickManager.OnTick -= HandleMovement;
    private void Start() => Initialize();

    protected virtual void Initialize()
    {
        _isAlive = true;
        _moveDir = Vector2Int.zero;

        _body = new();
        _renderers = new();

        Vector2Int startCell = GameManager.Instance.GetCenterCell();

        _body.Add(startCell);
        _renderers.Add(transform.GetChild(0).GetComponent<SpriteRenderer>());

        UpdateVisual();
    }


    private void HandleMovement()
    {
        if (!_isAlive || _moveDir == Vector2Int.zero) return;

        Vector2Int next = _body[0] + _moveDir;

        if (!GameManager.Instance.IsInsideCell(next))
        {
            if (GameManager.Instance.DieOnContactWithWall)
            {
                Die();
                return;
            }

            next = GameManager.Instance.WrapCell(next);
        }

        if (_body.Contains(next))
        {
            Die();
            return;
        }

        _body.Insert(0, next);
        _body.RemoveAt(_body.Count - 1);

        UpdateVisual();
    }
    
    protected void UpdateVisual()
    {
        for (int i = 0; i < _body.Count; i++)
            _renderers[i].transform.localPosition = GameManager.Instance.CellToWorld(_body[i]);
    }

    private void Die()
    {
        _isAlive = false;
        _moveDir = Vector2Int.zero;
    }
}
