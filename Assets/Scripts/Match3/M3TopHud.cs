using TMPro;
using UnityEngine;

namespace Match3
{
    public class M3TopHud : MonoBehaviour
    {
        [SerializeField] private GameOverViewPresenter gameOverViewPresenter;
        [SerializeField] private TextMeshProUGUI remainingText;
        
        public void SetRemainingMoves(int countText)
        {
            remainingText.text = countText.ToString();
        }
        
        public void OnGameWin()
        {
            gameOverViewPresenter.ShowWin();
        }

        public void OnGameLose()
        {
            gameOverViewPresenter.ShowLose();
        }
    }
}
