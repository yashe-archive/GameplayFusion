using UnityEngine;

namespace Match3
{ 
    public class M3GameOverViewPresenter : MonoBehaviour
    {
        private const string GameOverShow = "";
        
        [SerializeField]private GameObject losePanelContentParent;
        [SerializeField]private GameObject winPanelContentParent;
        [SerializeField]private Animator animator;

        private void Start()
        {
            ResetContentState();
        }
        
        private void UpdateContentState(bool win)
        {
            ResetContentState();
            losePanelContentParent.SetActive(!win);
            winPanelContentParent.SetActive(win);
        }

        private void ResetContentState()
        {
            losePanelContentParent.SetActive(false);
            winPanelContentParent.SetActive(false);
        }
    
        public void ShowLose()
        {
            UpdateContentState(win: false);
            if (animator) 
                animator.Play(GameOverShow);
        }

        public void ShowWin()
        {
            UpdateContentState(win: true);
            if (animator)
                animator.Play(GameOverShow);
        }

    }
}
