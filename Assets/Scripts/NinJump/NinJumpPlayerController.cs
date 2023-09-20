using UnityEngine;
using UnityEngine.InputSystem;

namespace NinJump
{
    public class NinJumpPlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 1f;
        [SerializeField] private Animator animator;
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private InputAction inputAction;
        
        private readonly Vector2 _rightWallPosition = new(1.65f,0f);
        private readonly Vector2 _leftWallPosition = new(-1.65f,0f);
        
        private bool _shouldFlip;
        private bool _isMoving;
        private Vector2 _targetPosition;

        private static readonly int PlayerJumpAnimation = Animator.StringToHash("Jump");

        private void Start()
        {
            inputAction.performed -= OnMove;
            inputAction.performed += OnMove;
            inputAction.Enable();
            _targetPosition = _rightWallPosition;
        }
        
        private void OnDisable()
        {
            inputAction.performed -= OnMove;
            inputAction.Disable();
        }

        private void FixedUpdate()
        {
            var position = transform.position;
            _isMoving = Mathf.Abs(Vector2.Distance(position, _targetPosition)) > 0.1f;
            rb.MovePosition(Vector2.Lerp(position, _targetPosition, moveSpeed * Time.deltaTime));
        }

        private void OnMove(InputAction.CallbackContext obj)
        {
            if(_isMoving)
                return;
            SwitchWall();
        }

        private void SwitchWall()
        {
            animator.Play(PlayerJumpAnimation);
            spriteRenderer.flipY = !_shouldFlip;
            _targetPosition = _shouldFlip ? _rightWallPosition : _leftWallPosition;
            _shouldFlip = !_shouldFlip;
        }
    }
}