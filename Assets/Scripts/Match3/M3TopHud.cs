using TMPro;
using UnityEngine;

namespace Match3
{
    public class M3TopHud : MonoBehaviour
    {
        [SerializeField] private M3GameOverViewPresenter m3GameOverViewPresenter;
        [SerializeField] private TextMeshProUGUI remainingText;
        
        public void SetRemainingMoves(int countText)
        {
            remainingText.text = countText.ToString();
        }
        
        public void OnGameWin()
        {
            m3GameOverViewPresenter.ShowWin();
        }

        public void OnGameLose()
        {
            m3GameOverViewPresenter.ShowLose();
        }
    }
}
