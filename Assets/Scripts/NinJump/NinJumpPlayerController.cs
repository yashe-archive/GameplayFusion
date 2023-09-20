using System;
using System.Collections;
using JetBrains.Annotations;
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
        private bool _isDead;
        private Vector2 _targetPosition;

        private static readonly int PlayerJumpAnimation = Animator.StringToHash("Jump");
        private static readonly int PlayerDeathAnimation = Animator.StringToHash("Death");

        private void Start()
        {
            _targetPosition = _rightWallPosition;
            rb.MovePosition(_targetPosition);
            _isDead = false;
            
            inputAction.performed -= OnMove;
            inputAction.performed += OnMove;
            inputAction.Enable();
            
            NinJumpPlayerManager.OnPlayerHpChanged -= OnPlayerHpChanged;
            NinJumpPlayerManager.OnPlayerHpChanged += OnPlayerHpChanged;
            
            NinJumpPlayerManager.OnCollectiblesCollected -= OnCollectiblesCollected;
            NinJumpPlayerManager.OnCollectiblesCollected += OnCollectiblesCollected;
        }
        
        private void OnDisable()
        {
            inputAction.performed -= OnMove;
            inputAction.Disable();
            NinJumpPlayerManager.OnPlayerHpChanged -= OnPlayerHpChanged;
            NinJumpPlayerManager.OnCollectiblesCollected -= OnCollectiblesCollected;
        }

        private void FixedUpdate()
        {
            if(_isDead) return;
            var position = transform.position;
            _isMoving = Mathf.Abs(Vector2.Distance(position, _targetPosition)) > 0.1f;
            rb.MovePosition(Vector2.Lerp(position, _targetPosition, moveSpeed * Time.deltaTime));
        }

        private void OnMove(InputAction.CallbackContext obj)
        {
            if(_isMoving || _isDead)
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

        private IEnumerator OnPlayerHit(Action callback = null)
        {
            for (var i = 0; i < 5; i++)
            {
                spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
                yield return new WaitForSeconds(0.08f);
                // ReSharper disable once Unity.InefficientPropertyAccess
                spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
                yield return new WaitForSeconds(0.08f);
            }
            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
            callback?.Invoke();
        }
        
        private static IEnumerator PlayAfterDelay(float delay,Action callback = null)
        {
            yield return new WaitForSeconds(delay);
            callback?.Invoke();
        }

        private void OnCollectiblesCollected(int obj)
        {
            if (obj != NinJumpPlayerManager.MaxCollectiblesCount) return;
            inputAction.Disable();
            StartCoroutine(PlayAfterDelay(0.385f, () => { Time.timeScale = 0; }));
        }


        private void OnPlayerHpChanged(int obj)
        {
            if (obj is <= -1 or >= 3) return;
            StartCoroutine(OnPlayerHit(OnAnimationEnd));

            void OnAnimationEnd()
            {
                if (obj != 0) return;
                animator.Play(PlayerDeathAnimation);
                _isDead = true;
                StartCoroutine(PlayAfterDelay(0.12f, () =>
                {
                    var pos = new Vector2(1.78f, 0f);
                    if (_shouldFlip)
                        pos *= -1;
                    rb.MovePosition(pos);
                }));
            }
        }
        
        [UsedImplicitly]
        private void OnPlayerDeath()
        {
            Time.timeScale = 0;
        }
    }
}