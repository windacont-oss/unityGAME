using RealLifeStory.Core;
using UnityEngine;

namespace RealLifeStory.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public void OnStartButtonClicked()
        {
            GameManager.Instance.StartNewGame();
        }

        public void OnQuitButtonClicked()
        {
            GameManager.Instance.QuitGame();
        }
    }
}
