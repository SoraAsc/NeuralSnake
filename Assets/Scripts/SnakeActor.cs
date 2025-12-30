using System.Collections.Generic;
using NNW.Core.RL;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnakeActor : MonoBehaviour
{
    private QLearningAgent _agent;
    [SerializeField] private SpriteRenderer _tilePrefab;
    [SerializeField] private List<(SpriteRenderer sR, Vector3Int pos)> _snake;
    [SerializeField] private Vector3Int _moveDir;
    [SerializeField] private Color headColor, bodyColor;

    private MainControls _mainControl;

    private void Awake() => _mainControl = new();

    private void OnEnable()
    {
        _mainControl.Enable();
        TickManager.OnTick += HandleMovement;
    }

    private void OnDisable()
    {
        _mainControl.Disable();
        TickManager.OnTick -= HandleMovement;
    }

    private void Start()
    {
        _agent = QLearningAgent.Create(
            GameManager.Instance.Env.GetNumStates(),
            GameManager.Instance.Env.GetNumActions()
        );
        transform.localPosition = new(0.5f, 0.5f, -8f);
        _moveDir = Vector3Int.zero;
        _mainControl.Player.Move.performed += HandleDirection;

        _snake = new()
        {
            (transform.GetChild(0).GetComponent<SpriteRenderer>(), Vector3Int.zero)
        };
    }

    private void HandleMovement()
    {
        for (int i = _snake.Count - 1; i >= 1; i--)
        {
            _snake[i] = (_snake[i].sR, _snake[i - 1].pos + _moveDir);
            _snake[i].sR.transform.localPosition = _snake[i].pos;
            _snake[i].sR.color = bodyColor;
        }
        _snake[0] = (_snake[0].sR, _snake[0].pos + _moveDir);
        _snake[0].sR.transform.localPosition = _snake[0].pos;
        _snake[0].sR.color = headColor;
    }
    
    private void GrowBody()
    {
        
    }

    private void HandleDirection(InputAction.CallbackContext ctx)
    {
        Vector2 input = ctx.ReadValue<Vector2>();
        Vector3Int newDir = new(
            Mathf.RoundToInt(input.x),
            Mathf.RoundToInt(input.y),
            0
        );
        if (newDir == Vector3Int.zero) return;
        if (_snake.Count > 1 && newDir + _moveDir == Vector3Int.zero) return;
        _moveDir = newDir;
    }
}
