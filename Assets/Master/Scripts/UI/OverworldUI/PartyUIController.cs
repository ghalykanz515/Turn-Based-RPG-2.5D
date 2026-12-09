using System.Collections;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Core.Events;
using RPGTest.Data;

namespace RPGTest.UI.OverworldUI
{
    public class PartyUIController : MonoBehaviour
    {
        [Header("Party Component Setting")]
        public Transform partyListParent;
        public GameObject partyMemberPrefab;

        private IEnumerator Start()
        {
            yield return new WaitForEndOfFrame();
            Rebuild();
        }

        private void OnEnable()
        {
            EventBus<PartyUpdatedEvent>.Subscribe(OnPartyUpdated);
        }

        private void OnDisable()
        {
            EventBus<PartyUpdatedEvent>.Unsubscribe(OnPartyUpdated);
        }

        private void OnPartyUpdated(PartyUpdatedEvent eventData)
        {
            Rebuild();
        }

        private void Rebuild()
        {
            if (partyMemberPrefab == null || partyListParent == null) return;

            foreach (Transform child in partyListParent)
            {
                Destroy(child.gameObject);
            }

            if (!ServiceLocator.Current.TryGet(out PartyService party)) return;

            foreach (CharacterRuntime member in party.Members)
            {
                GameObject newUISlot = Instantiate(partyMemberPrefab, partyListParent);
                PartyMemberUIElement uiElement = newUISlot.GetComponent<PartyMemberUIElement>();

                if (uiElement != null)
                {
                    uiElement.SetupUI(member);
                }
            }
        }
    }
}
