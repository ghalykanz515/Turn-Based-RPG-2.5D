using System;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Core.Events;
using RPGTest.Data;

namespace RPGTest.Core.Services
{
    [Serializable]
    public class InventorySlot
    {
        [SerializeField] private ItemData item;
        [SerializeField] private int amount;

        public ItemData Item 
        { 
            get { return item; } 
        }
        public int Amount
        {
            get { return amount; }
        }

        public InventorySlot() { }

        public InventorySlot(ItemData item, int amount)
        {
            this.item = item;
            this.amount = amount;
        }

        internal void Change(int delta) => amount += delta;
    }

    public class Inventory
    {
        private readonly List<InventorySlot> slots = new List<InventorySlot>();

        public IReadOnlyList<InventorySlot> Slots => slots;

        public int GetAmount(ItemData item)
        {
            InventorySlot slot = slots.Find(s => s.Item == item);
            return slot != null ? slot.Amount : 0;
        }

        public void Reset(IEnumerable<InventorySlot> startingItems)
        {
            slots.Clear();
            foreach (InventorySlot start in startingItems)
            {
                if (start != null && start.Item != null && start.Amount > 0)
                {
                    AddSilently(start.Item, start.Amount);
                }
            }
            NotifyChanged();
        }

        public void Add(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0) return;

            AddSilently(item, amount);
            NotifyChanged();
        }

        public bool TryUse(ItemData item)
        {
            InventorySlot slot = slots.Find(s => s.Item == item);
            if (slot == null || slot.Amount <= 0) return false;

            slot.Change(-1);
            if (slot.Amount <= 0) slots.Remove(slot);

            NotifyChanged();
            return true;
        }

        private void AddSilently(ItemData item, int amount)
        {
            InventorySlot slot = slots.Find(s => s.Item == item);
            if (slot != null)
            {
                slot.Change(amount);
            }
            else
            {
                slots.Add(new InventorySlot(item, amount));
            }
        }

        private static void NotifyChanged()
        {
            EventBus<InventoryChangedEvent>.Publish(new InventoryChangedEvent());
        }
    }
}
