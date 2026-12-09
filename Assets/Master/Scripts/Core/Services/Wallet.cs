using RPGTest.Architecture;
using RPGTest.Core.Events;

namespace RPGTest.Core.Services
{
    public class Wallet
    {
        public int Gold { get; private set; }

        public void Reset(int startingGold)
        {
            Gold = startingGold;
            NotifyChanged();
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;

            Gold += amount;
            NotifyChanged();
        }

        public bool CanAfford(int amount) => Gold >= amount;

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Gold < amount) return false;

            Gold -= amount;
            NotifyChanged();
            return true;
        }

        private void NotifyChanged()
        {
            EventBus<GoldChangedEvent>.Publish(new GoldChangedEvent { NewGold = Gold });
        }
    }
}
