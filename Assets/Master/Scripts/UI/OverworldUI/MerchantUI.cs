using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Fungus;
using RPGTest.Architecture;
using RPGTest.Core.Events;
using RPGTest.Core.Services;
using RPGTest.Data;

namespace RPGTest.UI.OverworldUI
{
    public class MerchantUI : MonoBehaviour
    {
        [Header("Main Panel")]
        public GameObject shopPanel;
        public TMP_Text playerGoldText;

        [Header("Button Item")]
        public Button buyHealthPotionBtn;
        public Button buyManaPotionBtn;
        public Button healPartyBtn;
        public Button exitBtn;

        [Header("Item Data")]
        public ItemData hpPotionData;
        public ItemData mpPotionData;
        [SerializeField] private int healPartyCost = 300;

        [Header("Item Counts")]
        public TMP_Text hpPotionOwnedText;
        public TMP_Text mpPotionOwnedText;

        [Header("Upgrade Parties")]
        public GameObject upgradeButtonPrefab;
        public Transform upgradeContainer;

        private bool isOpen;

        private void Start()
        {
            buyHealthPotionBtn.onClick.AddListener(() => TryBuy(hpPotionData));
            buyManaPotionBtn.onClick.AddListener(() => TryBuy(mpPotionData));
            healPartyBtn.onClick.AddListener(HealParty);
            exitBtn.onClick.AddListener(CloseShop);
        }

        private void OnEnable()
        {
            EventBus<GoldChangedEvent>.Subscribe(OnGoldChanged);
            EventBus<InventoryChangedEvent>.Subscribe(OnInventoryChanged);
        }

        private void OnDisable()
        {
            EventBus<GoldChangedEvent>.Unsubscribe(OnGoldChanged);
            EventBus<InventoryChangedEvent>.Unsubscribe(OnInventoryChanged);

            if (isOpen) SetShopOpen(false);
        }

        // Called from Fungus.
        public void OpenShop()
        {
            if (SayDialog.ActiveSayDialog != null)
            {
                SayDialog.ActiveSayDialog.gameObject.SetActive(false);
            }

            if (MenuDialog.ActiveMenuDialog != null)
            {
                MenuDialog.ActiveMenuDialog.gameObject.SetActive(false);
            }

            shopPanel.SetActive(true);
            SetShopOpen(true);

            UpdateGoldDisplay();
            UpdateItemOwnedDisplay();
            RefreshUpgradeList();
        }

        public void CloseShop()
        {
            shopPanel.SetActive(false);
            SetShopOpen(false);

            Flowchart.BroadcastFungusMessage("TokoTutup");
        }

        private void SetShopOpen(bool open)
        {
            isOpen = open;
            if (ServiceLocator.Current.TryGet(out GameplayState state))
            {
                state.SetShopOpen(open);
            }
        }

        // Display

        private void OnGoldChanged(GoldChangedEvent eventData) 
        { 
            UpdateGoldDisplay();
        }
        
        private void OnInventoryChanged(InventoryChangedEvent eventData) 
        { 
            UpdateItemOwnedDisplay();
        }

        private void UpdateGoldDisplay()
        {
            if (playerGoldText != null && ServiceLocator.Current.TryGet(out Wallet wallet))
            {
                playerGoldText.text = $"G{wallet.Gold}";
            }
        }

        private void UpdateItemOwnedDisplay()
        {
            if (!ServiceLocator.Current.TryGet(out Inventory inventory)) return;

            if (hpPotionOwnedText != null)
            {
                hpPotionOwnedText.text = $"Owned: {inventory.GetAmount(hpPotionData)}";
            }

            if (mpPotionOwnedText != null)
            {
                mpPotionOwnedText.text = $"Owned: {inventory.GetAmount(mpPotionData)}";
            }
        }

        private void RefreshUpgradeList()
        {
            foreach (Transform child in upgradeContainer)
            {
                Destroy(child.gameObject);
            }

            if (!ServiceLocator.Current.TryGet(out PartyService party)) return;

            foreach (CharacterRuntime hero in party.Members)
            {
                GameObject btnObj = Instantiate(upgradeButtonPrefab, upgradeContainer);
                UpgradeHeroButton upgradeScript = btnObj.GetComponent<UpgradeHeroButton>();

                if (upgradeScript != null)
                {
                    upgradeScript.Setup(hero);
                }
            }
        }

        // Actions
        private void TryBuy(ItemData item)
        {
            if (item == null) return;
            if (!ServiceLocator.Current.TryGet(out Wallet wallet) || !ServiceLocator.Current.TryGet(out Inventory inventory)) return;

            if (wallet.TrySpend(item.price))
            {
                inventory.Add(item, 1);
                Debug.Log($"[Shop] Bought {item.itemName}");
            }
        }

        private void HealParty()
        {
            if (!ServiceLocator.Current.TryGet(out Wallet wallet) || !ServiceLocator.Current.TryGet(out PartyService party)) return;

            if (wallet.TrySpend(healPartyCost))
            {
                party.HealAll();
            }
        }
    }
}
