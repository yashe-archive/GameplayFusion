using System;
using UnityEngine;

namespace NinJump
{
    public class NinJumpPlayerManager : MonoBehaviour
    {
        public const int MaxCollectiblesCount = 3; 
        
        public static Action<int> OnPlayerHpChanged;
        public static Action<int> OnCollectiblesCollected;
        [SerializeField] private int healthPoints;
        [SerializeField] private int collectiblePoints;

        private void Start()
        {
            OnPlayerHpChanged?.Invoke(healthPoints);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("NinJumpFinalWall"))
            {
                healthPoints = 0;
                OnPlayerHpChanged?.Invoke(healthPoints);
            }
            
            if (other.CompareTag("NinJumpCollectible"))
            {
                Destroy(other.gameObject);
                ++collectiblePoints;
                OnCollectiblesCollected?.Invoke(collectiblePoints);
            }
            
            if (!other.CompareTag("NinJumpEnemy")) return;
            healthPoints--;
            OnPlayerHpChanged?.Invoke(healthPoints);
        }
    }
}
