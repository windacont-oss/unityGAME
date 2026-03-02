using UnityEngine;
using UnityEngine.SceneManagement;

namespace RealLifeStory.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string gameplayScene = "CityDay";

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartNewGame()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneManager.LoadScene(gameplayScene);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneManager.LoadScene(mainMenuScene);
        }

        public void SetPause(bool value)
        {
            IsPaused = value;
            Time.timeScale = value ? 0f : 1f;
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
