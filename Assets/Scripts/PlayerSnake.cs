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
        if (input == Vector2.zero) return;

        Vector2Int newDir;
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            newDir = new Vector2Int((int)Mathf.Sign(input.x), 0);
        else
            newDir = new Vector2Int(0, (int)Mathf.Sign(input.y));
        
        if (_body.Count > 1 && newDir + _moveDir == Vector2Int.zero) return;
        _tempMoveDir = newDir;
    }
}
