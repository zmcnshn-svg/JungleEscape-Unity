using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private VirtualJoystick joystick;
    [SerializeField] private Animator playerAnimator;

    private Rigidbody2D _rigidbody;

    private Vector2 _lastMoveDirection = Vector2.up;

	public Vector2 LastMoveDirection => _lastMoveDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 movementInput = joystick.Direction;

        _rigidbody.linearVelocity = movementInput * moveSpeed;

        bool isMoving = movementInput.magnitude > 0.1f;

        if (isMoving)
        {
            // Son bakılan yönü kaydediyoruz.
            _lastMoveDirection = movementInput.normalized;
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsMoving", isMoving);

            playerAnimator.SetFloat("MoveX", movementInput.x);
            playerAnimator.SetFloat("MoveY", movementInput.y);

            playerAnimator.SetFloat("LastMoveX", _lastMoveDirection.x);
            playerAnimator.SetFloat("LastMoveY", _lastMoveDirection.y);
        }
    }
}