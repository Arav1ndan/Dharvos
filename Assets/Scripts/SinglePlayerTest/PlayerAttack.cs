using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private PlayerInput _playerInput;
    private InputAction _attackAction;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _attackAction = _playerInput.actions["Fire"];
    }

    private void OnEnable()
    {
        _attackAction.performed += OnAttack;
    }
    private void OnDisable()
    {
        _attackAction.performed -= OnAttack;
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        Debug.Log("Attack button pressed!");

        DoAttack();
    }
    private void DoAttack()
    {
        Debug.Log("performing attack..");
    }
}
