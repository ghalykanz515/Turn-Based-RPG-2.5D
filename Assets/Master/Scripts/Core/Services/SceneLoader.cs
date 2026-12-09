using UnityEngine.SceneManagement;

namespace RPGTest.Core.Services
{
    public static class SceneLoader
    {
        public static void LoadMainMenu() 
        { 
            Load(SceneNames.MainMenu);
        }

        public static void LoadOverworld() 
        { 
            Load(SceneNames.Overworld);
        }

        public static void LoadBattle() 
        { 
            Load(SceneNames.Battle);
        }

        public static void ReloadCurrent() 
        { 
            Load(SceneManager.GetActiveScene().name);
        }

        private static void Load(string sceneName)
        {
            TimeScaleController.ClearAll();
            SceneManager.LoadScene(sceneName);
        }
    }
}
