using UnityEngine;
using UnityEngine.UI; 
using System.Collections;
using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Battle;
using RPGTest.Data;

namespace RPGTest.UI.BattleUI 
{
    public class PlayerActionMenu : MonoBehaviour
    {
        [Header("UI Ref")]
        [SerializeField] private RectTransform menuRect; 

        [Header("Skill Spawner")]
        [SerializeField] private GameObject skillButtonPrefab;
        [SerializeField] private Transform skillContainer; 

        [Header("Animation Settings")]
        [SerializeField] private float shownPositionY = -672.6f;
        [SerializeField] private float hiddenPositionY = -1831.8f;
        [SerializeField] private float animationDuration = 0.25f;

        [Header("Item Spawner")]
        [SerializeField] private GameObject itemButtonPrefab;
        [SerializeField] private Transform itemContainer;

        private BattleSystem battleSystem; 
        private bool isExpanded = false;
        private Coroutine currentAnimation;

        private void Awake()
        {
            menuRect.anchoredPosition = new Vector2(menuRect.anchoredPosition.x, hiddenPositionY);
        }

        public void SetupMenu(BattleSystem manager)
        {
            battleSystem = manager;
        }

        public void ShowMenu(BattleUnit playerUnit)
        {
            if (isExpanded) return;

            if (skillContainer != null && skillButtonPrefab != null)
            {
                foreach (Transform child in skillContainer) 
                {
                    if (itemContainer != null && child == itemContainer)
                    {
                        continue;
                    }

                    Destroy(child.gameObject);
                }

                foreach (SkillData skill in playerUnit.myDataRef.skills)
                {
                    GameObject btnObj = Instantiate(skillButtonPrefab, skillContainer);
                    SkillActionButton skillBtn = btnObj.GetComponent<SkillActionButton>();
                    
                    if (skillBtn != null) 
                    {
                        skillBtn.Setup(skill, battleSystem, this, playerUnit.CurrentMP);
                    }
                }
            }

            if (itemContainer != null && itemButtonPrefab != null)
            {
                foreach (Transform child in itemContainer) Destroy(child.gameObject);

                if (ServiceLocator.Current.TryGet(out Inventory inventory))
                {
                    foreach (InventorySlot slot in inventory.Slots)
                    {
                        if (slot.Amount > 0)
                        {
                            GameObject btnObj = Instantiate(itemButtonPrefab, itemContainer);
                            ItemActionButton itemBtn = btnObj.GetComponent<ItemActionButton>();
                            if (itemBtn != null) itemBtn.Setup(slot.Item, slot.Amount, battleSystem);
                        }
                    }
                }
            }

            isExpanded = true;
            AnimateTo(shownPositionY);
        }

        public void HideMenu()
        {
            if (!isExpanded) return;
            
            isExpanded = false;
            AnimateTo(hiddenPositionY);
        }

        private void AnimateTo(float targetY)
        {
            if (currentAnimation != null) 
            {
                StopCoroutine(currentAnimation);
            }

            currentAnimation = StartCoroutine(AnimateMenuCoroutine(targetY));
        }

        private IEnumerator AnimateMenuCoroutine(float targetY)
        {
            float time = 0;
            Vector2 startPos = menuRect.anchoredPosition;
            Vector2 targetPos = new Vector2(startPos.x, targetY);

            while (time < animationDuration)
            {
                time += Time.deltaTime;
                float t = Mathf.SmoothStep(0, 1, time / animationDuration); 
                menuRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }

            menuRect.anchoredPosition = targetPos;
        }
    }
}