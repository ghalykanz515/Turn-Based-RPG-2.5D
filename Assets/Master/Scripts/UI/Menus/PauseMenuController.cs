using UnityEngine;
using UnityEngine.UI;
using RPGTest.Architecture;
using RPGTest.Core;
using RPGTest.Core.Managers;
using RPGTest.Core.Services;

namespace RPGTest.UI.Menus
{
    public class PauseMenuController : MonoBehaviour
    {
        public GameObject pausePanel;
        public Button resumeButton;
        public Button restartButton;
        public Button quitButton;

        private PlayerControls playerControls;
        private bool isPaused = false;

        private void Awake()
        {
            playerControls = new PlayerControls();
            playerControls.Gameplay.Pause.performed += _ => TogglePause();
        }

        private void Start()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(ResumeGame);
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(RestartGame);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitToMainMenu);
            }
        }

        private void OnEnable()
        {
            playerControls.Gameplay.Enable();
        }

        private void OnDisable()
        {
            playerControls.Gameplay.Disable();
        }

        private void TogglePause()
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }

        private void PauseGame()
        {
            pausePanel.SetActive(true);
            TimeScaleController.Request(this, 0f);
            isPaused = true;
        }

        private void ResumeGame()
        {
            pausePanel.SetActive(false);
            TimeScaleController.Release(this);
            isPaused = false;
        }

        private void RestartGame()
        {
            if (ServiceLocator.Current.TryGet(out GameManager gameManager))
            {
                gameManager.StartNewGame();
            }

            SceneLoader.ReloadCurrent();
        }

        private void QuitToMainMenu()
        {
            SceneLoader.LoadMainMenu();
        }
    }
}