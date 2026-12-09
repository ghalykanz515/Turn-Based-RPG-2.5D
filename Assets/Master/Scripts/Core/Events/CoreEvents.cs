using UnityEngine;

namespace RPGTest.Core.Events
{
    public struct UnitDamagedEvent
    {
        public Vector3 PopupPosition;
        public int Amount;

        public UnitDamagedEvent(Vector3 popupPosition, int amount)
        {
            PopupPosition = popupPosition;
            Amount = amount;
        }
    }
}
