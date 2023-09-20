using System;
using UnityEngine;

namespace NinJump
{
    public class WallMovement : MonoBehaviour
    {
        private const float WallSpeed = -1f;
        
        private void FixedUpdate()
        {
            transform.Translate(0, WallSpeed * Time.fixedDeltaTime, 0);
        }
    }
}
