using UnityEngine;
using UnityEngine.UI;

using RPGTest.Architecture;
using RPGTest.Core.Managers;
using RPGTest.Core.Services;

namespace RPGTest.UI.BattleUI 
{
    public class BattleLoseUI : MonoBehaviour
    {
        public GameObject losePanel;
        public Button restartButton;
        public Button quitButton;

        private void Start()
        {
            if (restartButton != null) 
            {
                restartButton.onClick.AddListener(RestartGame);
            }

            if (quitButton != null) 
            {
                quitButton.onClick.AddListener(QuitToMainMenu);
            }
        }

        public void ShowLosePanel()
        {
            losePanel.SetActive(true);
        }

        private void RestartGame()
        {
            if (ServiceLocator.Current.TryGet(out GameManager gameManager))
            {
                gameManager.StartNewGame();
            }

            SceneLoader.LoadOverworld();
        }

        private void QuitToMainMenu()
        {
            SceneLoader.LoadMainMenu();
        }
    }
}