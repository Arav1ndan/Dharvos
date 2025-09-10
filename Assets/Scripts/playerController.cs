using UnityEngine;
using UnityEngine.InputSystem;

public class playerController : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 10.0f;

    [SerializeField]
    private Joystick _joystick;

    private Vector2 _moveVector;

    public void InputPlayer(InputAction.CallbackContext _context)
    {
        _moveVector = _context.ReadValue<Vector2>();
    }
    private void Update()
    {
        Vector3 movement = new Vector3(_moveVector.x, 0, _moveVector.y);
        movement.Normalize();
        transform.Translate(_moveSpeed * movement * Time.deltaTime);
    }
}
