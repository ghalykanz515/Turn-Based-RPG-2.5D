using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RPGTest.Data;
using RPGTest.Battle;

namespace RPGTest.UI.BattleUI 
{
    public class SkillActionButton : MonoBehaviour
    {
        public TMP_Text skillNameText;
        public TMP_Text mpCostText;
        public Button button;

        private SkillData mySkill;
        private BattleSystem battleSystem;
        private PlayerActionMenu menuParent;

        public void Setup(SkillData skill, BattleSystem system, PlayerActionMenu menu, int currentMP)
        {
            mySkill = skill;
            battleSystem = system;
            menuParent = menu;

            if (skillNameText != null) skillNameText.text = skill.skillName;
            
            if (mpCostText != null) 
            {
                mpCostText.text = skill.mpCost > 0 ? $"{skill.mpCost} MP" : "";
            }

            button.interactable = currentMP >= skill.mpCost;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnSkillClicked);
        }

        private void OnSkillClicked()
        {
            menuParent.HideMenu();
            battleSystem.OnClickAttackOption(mySkill);
        }
    }
}