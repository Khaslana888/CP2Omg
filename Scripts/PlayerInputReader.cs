using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    private InputAction _moveAction;
    private InputAction _dashAction;

    private Vector2 _moveInput;
    private bool _isDashPressed;

    public Vector2 MoveInput => _moveInput;

    private void Awake()
    {
        _moveAction = InputSystem.actions.FindAction(InputActionsNames.Move);
        _dashAction = InputSystem.actions.FindAction(InputActionsNames.Dash);
    }

    private void Update()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();

        if (_dashAction.WasPressedThisFrame())
        {
            _isDashPressed = true;
        }
    }

    public bool TryConsumeDash()
    {
        if (_isDashPressed)
        {
            _isDashPressed = false;
            return true;
        }

        return false;
    }
}
