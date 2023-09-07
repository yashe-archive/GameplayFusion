using System;
using System.Collections;
using UnityEngine;

namespace Match3
{
    [RequireComponent(typeof(M3GamePiece))]
    public class M3MovablePiece : MonoBehaviour
    {
        private M3GamePiece _piece;
        
        private IEnumerator _moveCoroutine;

        private void Awake()
        {
            _piece = GetComponent<M3GamePiece>();
        }

        public void Move(int newX, int newY, float time)
        {
            if (_moveCoroutine != null)
            {
                StopCoroutine(_moveCoroutine);
                _moveCoroutine = null;
            }

            _moveCoroutine = MoveCoroutine(newX, newY, time);
            gameObject.SetActive(true);
            StartCoroutine(_moveCoroutine);
        }

        private IEnumerator MoveCoroutine(int newX, int newY, float time)
        {
            _piece.X = newX;
            _piece.Y = newY;
        
            var startPos = transform.position;
            var endPos = (Vector3) _piece.M3GridRef.GetWorldPosition(newX, newY);

            for (var t = 0f; t <= 1 * time; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(startPos, endPos, t / time);
                yield return 0;
            }

            transform.position = endPos;
        }
    }
}