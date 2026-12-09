using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Data;

namespace RPGTest.Core.Managers
{
    [DefaultExecutionOrder(-1000)]
    public class GameManager : MonoBehaviour
    {
        [Header("New Game Settings")]
        [FormerlySerializedAs("activeParty")]
        [SerializeField] private List<CharacterData> startingParty = new List<CharacterData>();

        [FormerlySerializedAs("currentGold")]
        [SerializeField] private int startingGold = 500;

        [FormerlySerializedAs("playerInventory")]
        [SerializeField] private List<InventorySlot> startingInventory = new List<InventorySlot>();

        private PartyService party;
        private Wallet wallet;
        private Inventory inventory;
        private WorldProgress worldProgress;
        private EncounterService encounters;
        private GameplayState gameplayState;

        private void Awake()
        {
            if (!ServiceLocator.Current.Register<GameManager>(this))
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
            CreateServices();
            StartNewGame();
        }

        private void OnDestroy()
        {
            ServiceLocator.Current.Unregister<GameManager>(this);
            ServiceLocator.Current.Unregister(party);
            ServiceLocator.Current.Unregister(wallet);
            ServiceLocator.Current.Unregister(inventory);
            ServiceLocator.Current.Unregister(worldProgress);
            ServiceLocator.Current.Unregister(encounters);
            ServiceLocator.Current.Unregister(gameplayState);
        }

        private void CreateServices()
        {
            party = new PartyService();
            wallet = new Wallet();
            inventory = new Inventory();
            worldProgress = new WorldProgress();
            encounters = new EncounterService();
            gameplayState = new GameplayState();

            ServiceLocator.Current.Register(party);
            ServiceLocator.Current.Register(wallet);
            ServiceLocator.Current.Register(inventory);
            ServiceLocator.Current.Register(worldProgress);
            ServiceLocator.Current.Register(encounters);
            ServiceLocator.Current.Register(gameplayState);
        }

        public void StartNewGame()
        {
            party.Reset(startingParty);
            wallet.Reset(startingGold);
            inventory.Reset(startingInventory);
            worldProgress.Reset();
            encounters.Reset();
            gameplayState.Reset();
        }
    }
}
