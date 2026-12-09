using UnityEngine;
using UnityEngine.UI;

using RPGTest.Architecture;
using RPGTest.Core.Managers;
using RPGTest.Core.Services;

namespace RPGTest.UI.Menus
{
    public class MainMenuController : MonoBehaviour
    {
        public Button startButton;
        public Button quitButton;

        private void Start()
        {
            if (startButton != null) 
            {
                startButton.onClick.AddListener(StartGame);
            }

            if (quitButton != null) 
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        private void StartGame()
        {
            if (ServiceLocator.Current.TryGet(out GameManager gameManager))
            {
                gameManager.StartNewGame();
            }

            SceneLoader.LoadOverworld();
        }

        private void QuitGame()
        {
            Application.Quit();
        }
    }
}