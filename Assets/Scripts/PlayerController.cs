using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Takes and handles input and movement for a player character
namespace Characters.Player
{
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 1f;
        public float collisionOffset = 0.05f;
        public ContactFilter2D movementFilter;

        private Vector2 _movementInput;
        private SpriteRenderer _spriteRenderer;
        private Rigidbody2D _rb;
        private Animator _animator;
        private readonly List<RaycastHit2D> _castCollisions = new();

        private bool _canMove = true;
        private static readonly int IsMoving = Animator.StringToHash("isMoving");
    
        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void FixedUpdate()
        {
            if (!_canMove) return;
            // If movement input is not 0, try to move
            if (_movementInput != Vector2.zero)
            {

                var success = TryMove(_movementInput);

                if (!success)
                {
                    success = TryMove(new Vector2(_movementInput.x, 0));
                }

                if (!success)
                {
                    success = TryMove(new Vector2(0, _movementInput.y));
                }

                _animator.SetBool(IsMoving, success);
            }
            else
            {
                _animator.SetBool(IsMoving, false);
            }

            _spriteRenderer.flipX = _movementInput.x switch
            {
                // Set direction of sprite to movement direction
                < 0 => true,
                > 0 => false,
                _ => _spriteRenderer.flipX
            };
        }

        private bool TryMove(Vector2 direction)
        {
            if (direction == Vector2.zero) return false;
            // Check for potential collisions
            var count = _rb.Cast(
                direction, // X and Y values between -1 and 1 that represent the direction from the body to look for collisions
                movementFilter, // The settings that determine where a collision can occur on such as layers to collide with
                _castCollisions, // List of collisions to store the found collisions into after the Cast is finished
                moveSpeed * Time.fixedDeltaTime + collisionOffset); // The amount to cast equal to the movement plus an offset

            if (count != 0) return false;
            _rb.MovePosition(_rb.position + direction * moveSpeed * Time.fixedDeltaTime);
            return true;
            // Can't move if there's no direction to move in
        }

        private void OnMove(InputValue movementValue)
        {
            _movementInput = movementValue.Get<Vector2>();
        }

        public void LockMovement() {
            _canMove = false;
        }

        public void UnlockMovement() {
            _canMove = true;
        }
    }
}
