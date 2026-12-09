using Fungus;

namespace RPGTest.Core.Services
{
    public class GameplayState
    {
        public bool IsCutscenePlaying { get; private set; }
        public bool IsShopOpen { get; private set; }

        public static bool IsDialogOpen
        {
            get
            {
                bool isSaying = SayDialog.ActiveSayDialog != null && SayDialog.ActiveSayDialog.gameObject.activeInHierarchy;
                bool isMenuing = MenuDialog.ActiveMenuDialog != null && MenuDialog.ActiveMenuDialog.gameObject.activeInHierarchy;
                return isSaying || isMenuing;
            }
        }

        public bool IsPlayerInputBlocked => IsCutscenePlaying || IsShopOpen || IsDialogOpen;

        public void SetCutscenePlaying(bool playing) 
        { 
            IsCutscenePlaying = playing;
        }

        public void SetShopOpen(bool open) 
        { 
            IsShopOpen = open;
        }

        public void Reset()
        {
            IsCutscenePlaying = false;
            IsShopOpen = false;
        }
    }
}
