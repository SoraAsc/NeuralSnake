using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSnake : SnakeActor
{
    private MainControls _mainControl;

    private void Awake() => _mainControl = new();

    protected override void OnEnable()
    {
        _mainControl.Enable();
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        _mainControl.Disable();
        base.OnDisable();
    }

    protected override void Initialize()
    {
        base.Initialize();
        _mainControl.Player.Move.performed += HandleDirection;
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
