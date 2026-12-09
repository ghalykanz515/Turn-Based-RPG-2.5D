namespace RPGTest.Core.Events 
{
    public struct PartyUpdatedEvent { }
    
    public struct GoldChangedEvent 
    { 
        public int NewGold; 
    }

    public struct InventoryChangedEvent { }
}