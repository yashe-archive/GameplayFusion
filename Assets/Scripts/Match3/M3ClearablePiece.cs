using System;
using System.Collections;
using UnityEngine;

namespace Match3
{
    public sealed class M3ClearablePiece : MonoBehaviour
    {
        private const string ClearAnimation = "ClearAnimation";
        private const float ClearAnimationDuration = 0.2f;
        [SerializeField] private Animator animator;
        public bool IsCleared { get; private set; }

        public void Clear()
        {
            IsCleared = true;
            StartCoroutine(ClearCoroutine());
        }

        private IEnumerator ClearCoroutine()
        {
            if (!animator) yield break;
            animator.Play(ClearAnimation);
            yield return new WaitForSeconds(ClearAnimationDuration);
            Destroy(gameObject);
        }
    }
}