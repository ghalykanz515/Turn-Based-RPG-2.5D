using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using RPGTest.Architecture;
using RPGTest.Data;
using RPGTest.Interfaces;
using RPGTest.Core.Managers;
using RPGTest.Core.Services;
using RPGTest.UI.BattleUI;
using RPGTest.Core;

namespace RPGTest.Battle.States 
{
    public class PlayerTurnState : IBattleState
    {
        private readonly BattleSystem system;
        private readonly BattleUnit playerUnit;
        private bool actionExecuted = false;

        public PlayerTurnState(BattleSystem system, BattleUnit playerUnit)
        {
            this.system = system;
            this.playerUnit = playerUnit;
        }

        public IEnumerator Enter()
        {
            actionExecuted = false;
            if (playerUnit.actionMenu != null)
            {
                playerUnit.actionMenu.ShowMenu(playerUnit);
            }
            yield return null;
        }

        public void CreateTargetButtons(SkillData skill)
        {
            if (actionExecuted) return;
            system.SelectedSkill = skill;

            foreach (BattleUnit unit in system.AllUnitsInBattle)
            {
                if (!unit.isPlayerTeam && !unit.IsDead)
                {
                    SpawnTargetButton(unit, () => system.OnTargetSelected(unit));
                }
            }
        }

        public void SelectTarget(BattleUnit targetEnemy)
        {
            if (actionExecuted) return;

            actionExecuted = true;

            ClearTargetButtons();

            system.StartCoroutine(ExecuteAttackSequence(targetEnemy));
        }

        private IEnumerator ExecuteAttackSequence(BattleUnit targetEnemy)
        {
            yield return system.Actions.UseSkill(playerUnit, targetEnemy, system.SelectedSkill, playSpecialIntro: true);

            system.IncrementTurnIndex();
            system.ProcessNextTurn();
        }

        public IEnumerator Exit()
        {
            yield return null;
        }

        public void CreateTargetButtonsForHeroes()
        {
            if (actionExecuted) return;

            foreach (BattleUnit unit in system.AllUnitsInBattle)
            {
                if (unit.isPlayerTeam && !unit.IsDead)
                {
                    SpawnTargetButton(unit, () => system.OnHeroTargetSelected(unit));
                }
            }
        }

        public void ExecuteItemToTarget(BattleUnit targetHero)
        {
            if (actionExecuted) return;

            actionExecuted = true;

            ClearTargetButtons();

            system.StartCoroutine(ItemSequence(targetHero));
        }

        private IEnumerator ItemSequence(BattleUnit targetHero)
        {
            ItemData usedItem = system.SelectedItem;

            if (ServiceLocator.Current.TryGet(out Inventory inventory)) 
            {
                inventory.TryUse(usedItem);
            }

            AudioManager.TryPlaySFX(usedItem.useSFX);
            system.FX.SpawnVFX(usedItem.useVFX, targetHero.transform.position + new Vector3(0, -0.8f, 0));

            if (playerUnit.animator != null) 
            {
                playerUnit.animator.SetTrigger(AnimParams.Hit);
            }

            yield return new WaitForSeconds(0.5f);

            if (usedItem.effectType == ConsumableType.HealHP)
            {
                targetHero.Heal(usedItem.effectValue);
            }
            else if (usedItem.effectType == ConsumableType.HealMP)
            {
                targetHero.GainMP(usedItem.effectValue);
            }

            yield return new WaitForSeconds(1.0f);

            system.SelectedItem = null;
            system.IncrementTurnIndex();
            system.ProcessNextTurn();
        }

        private void SpawnTargetButton(BattleUnit unit, UnityAction onClick)
        {
            GameObject btnObj = system.FX.SpawnPooled(system.targetButtonPrefab, Vector3.zero, Quaternion.identity);
            btnObj.transform.SetParent(system.targetCanvas, false);

            TargetButton targetBtn = btnObj.GetComponent<TargetButton>();
            targetBtn.SetupTarget(unit, system);

            targetBtn.button.onClick.RemoveAllListeners();
            targetBtn.button.onClick.AddListener(onClick);
        }

        private void ClearTargetButtons()
        {
            for (int i = system.targetCanvas.childCount - 1; i >= 0; i--)
            {
                BattleCinematicManager.Despawn(system.targetCanvas.GetChild(i).gameObject);
            }
        }
    }
}