using System.Collections.Generic;
using UnityEngine;

public abstract class SnakeActor : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _tilePrefab;
    [SerializeField] protected List<(SpriteRenderer sR, Vector3Int pos)> _snake;
    [SerializeField] protected Vector3Int _moveDir;
    [SerializeField] private Color headColor, bodyColor;

    protected bool _isAlive = true;

    protected virtual void OnEnable() => TickManager.OnTick += HandleMovement;
    protected virtual void OnDisable() => TickManager.OnTick -= HandleMovement;

    private void Start() => Initialize();

    protected virtual void Initialize()
    {
        _isAlive = true;
        transform.localPosition = new(0.5f, 0.5f, -8f);
        _moveDir = Vector3Int.zero;

        _snake = new()
        {
            (transform.GetChild(0).GetComponent<SpriteRenderer>(), Vector3Int.zero)
        };
    }

    private void HandleMovement()
    {
        if (!_isAlive) return;

        for (int i = _snake.Count - 1; i >= 1; i--)
        {
            _snake[i] = (_snake[i].sR, _snake[i - 1].pos + _moveDir);
            _snake[i].sR.transform.localPosition = _snake[i].pos;
            // _snake[i].sR.color = bodyColor;
        }
        _snake[0] = (_snake[0].sR, _snake[0].pos + _moveDir);
        _snake[0].sR.transform.localPosition = _snake[0].pos;
        // _snake[0].sR.color = headColor;
        HandleCollision();
    }

    private void HandleCollision()
    {
        Vector3 pos = _snake[0].pos + transform.localPosition;
        if (_isAlive && !GameManager.Instance.IsInside(pos))
        {
            _moveDir = Vector3Int.zero;
            _isAlive = false;
        } 
    }
}
