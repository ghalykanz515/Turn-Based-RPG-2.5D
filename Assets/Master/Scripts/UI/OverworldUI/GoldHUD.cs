using UnityEngine;
using TMPro;
using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Core.Events;

namespace RPGTest.UI.OverworldUI
{
    public class GoldHUD : MonoBehaviour
    {
        public TMP_Text goldText;

        private void Start()
        {
            if (ServiceLocator.Current.TryGet(out Wallet wallet))
            {
                UpdateGoldDisplay(new GoldChangedEvent { NewGold = wallet.Gold });
            }
        }

        private void OnEnable() 
        {
            EventBus<GoldChangedEvent>.Subscribe(UpdateGoldDisplay);
        }

        private void OnDisable() 
        { 
            EventBus<GoldChangedEvent>.Unsubscribe(UpdateGoldDisplay);
        }

        private void UpdateGoldDisplay(GoldChangedEvent eventData)
        {
            if (goldText != null) 
            {
                goldText.text = eventData.NewGold.ToString();
            }
        }
    }
}