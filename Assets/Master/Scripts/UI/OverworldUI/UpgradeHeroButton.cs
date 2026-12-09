using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Data;

namespace RPGTest.UI.OverworldUI
{
    public class UpgradeHeroButton : MonoBehaviour
    {
        [Header("UI Ref")]
        public Image heroIcon;
        public TMP_Text heroNameLevelText;
        public TMP_Text costText;
        public Button upgradeButton;

        private CharacterRuntime myHero;

        public void Setup(CharacterRuntime hero)
        {
            myHero = hero;

            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(OnUpgradeClicked);

            UpdateUI();
        }

        private void OnUpgradeClicked()
        {
            if (!ServiceLocator.Current.TryGet(out Wallet wallet) || !ServiceLocator.Current.TryGet(out PartyService party)) return;

            if (wallet.TrySpend(myHero.UpgradeCost))
            {
                party.LevelUp(myHero);
                UpdateUI();
            }
            else
            {
                Debug.LogWarning("[Shop] Not enough gold to upgrade.");
            }
        }

        private void UpdateUI()
        {
            heroIcon.sprite = myHero.Data.characterPortrait;
            heroNameLevelText.text = $"{myHero.Name} Lvl.{myHero.Level}";
            costText.text = $"G{myHero.UpgradeCost}";
        }
    }
}
