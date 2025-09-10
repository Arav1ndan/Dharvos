using UnityEngine;
using UnityEngine.InputSystem;
//using static Unity.Cinemachine.InputAxisControllerBase<T>;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 10.0f;
    [SerializeField]
    private float _rotationSpeed = 5.0f;

    [SerializeField]
    private Joystick _joystick;

    private Vector2 _moveVector;
    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }
    public void MovePlayer(InputAction.CallbackContext _context)
    {
        _moveVector = _context.ReadValue<Vector2>();
    }
    private void Update()
    {  
        Vector3 movement = transform.right * _moveVector.x + transform.forward * _moveVector.y;

        if (movement.sqrMagnitude > 0.01f)
        {
            movement.Normalize();

            _characterController.Move(movement * _moveSpeed * Time.deltaTime);      
         
        }
    }
}
