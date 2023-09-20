using Match3;
using TMPro;
using UnityEngine;

namespace NinJump
{
    public class NinJumpUiManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private TextMeshProUGUI collectiblesCount;
        [SerializeField] private GameOverViewPresenter gameOverViewPresenter;

        private void Start()
        {
            NinJumpPlayerManager.OnPlayerHpChanged -= OnPlayerHpChanged;
            NinJumpPlayerManager.OnPlayerHpChanged += OnPlayerHpChanged;
            
            NinJumpPlayerManager.OnCollectiblesCollected -= OnCollectiblesCollected;
            NinJumpPlayerManager.OnCollectiblesCollected += OnCollectiblesCollected;
        }

        private void OnCollectiblesCollected(int obj)
        {
            if (collectiblesCount)
                collectiblesCount.text = obj.ToString();
            if (obj == NinJumpPlayerManager.MaxCollectiblesCount) 
                gameOverViewPresenter.ShowWin();
        }

        private void OnDisable()
        {
            NinJumpPlayerManager.OnPlayerHpChanged -= OnPlayerHpChanged;
            NinJumpPlayerManager.OnCollectiblesCollected -= OnCollectiblesCollected;
        }

        private void OnPlayerHpChanged(int obj)
        {
            if (healthText) 
                healthText.text = obj.ToString();
            if (obj == 0)
                gameOverViewPresenter.ShowLose();
        }
    }
}
