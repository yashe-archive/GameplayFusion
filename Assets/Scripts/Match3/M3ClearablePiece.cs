using System;
using System.Collections;
using UnityEngine;

namespace Match3
{
    [RequireComponent(typeof(M3GamePiece))]
    public sealed class M3ClearablePiece : MonoBehaviour
    {
        private const string ClearAnimation = "ClearAnimation";
        private const float ClearAnimationDuration = 0.5f;
        
        [SerializeField] private Animator animator;
        private M3GamePiece _piece;
        
        public bool IsCleared { get; private set;}

        private void Awake()
        {
            _piece = GetComponent<M3GamePiece>();
        }

        public void Clear(Action callback)
        {
            M3LevelBase.OnPieceCleared(_piece);
            IsCleared = true;
            StartCoroutine(ClearCoroutine(callback));
        }
        
        private IEnumerator ClearCoroutine(Action callback)
        { 
            if (!animator) yield break;
            animator.Play(ClearAnimation);
            yield return new WaitForSeconds(ClearAnimationDuration);
            Destroy(gameObject);
            callback?.Invoke();
        }
    }
}