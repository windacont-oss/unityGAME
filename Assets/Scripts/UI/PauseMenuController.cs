using RealLifeStory.Core;
using UnityEngine;

namespace RealLifeStory.UI
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject pauseRoot;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void TogglePause()
        {
            bool nextPauseState = !GameManager.Instance.IsPaused;
            GameManager.Instance.SetPause(nextPauseState);

            if (pauseRoot != null)
            {
                pauseRoot.SetActive(nextPauseState);
            }
        }

        public void OnResumeClicked()
        {
            GameManager.Instance.SetPause(false);
            if (pauseRoot != null)
            {
                pauseRoot.SetActive(false);
            }
        }

        public void OnMainMenuClicked()
        {
            GameManager.Instance.ReturnToMainMenu();
        }
    }
}
