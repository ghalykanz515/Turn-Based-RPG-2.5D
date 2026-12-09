using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Interfaces;
using RPGTest.Data;

namespace RPGTest.Battle.States 
{
    public class EnemyTurnState : IBattleState
    {
        private readonly BattleSystem system;
        private readonly BattleUnit enemyUnit;

        public EnemyTurnState(BattleSystem system, BattleUnit enemyUnit)
        {
            this.system = system;
            this.enemyUnit = enemyUnit;
        }

        public IEnumerator Enter()
        {
            yield return new WaitForSeconds(1.5f);

            List<BattleUnit> aliveHeroes = system.AllUnitsInBattle.FindAll(u => u.isPlayerTeam && u.CurrentHP > 0);

            if (enemyUnit.myDataRef.skills.Count == 0)
            {
                Debug.LogWarning($"[EnemyTurnState] {enemyUnit.unitName} has no skills; skipping its turn.");
            }
            else if (aliveHeroes.Count > 0)
            {
                BattleUnit targetHero = aliveHeroes[Random.Range(0, aliveHeroes.Count)];

                SkillData chosenSkill = enemyUnit.myDataRef.skills[0];
                for (int i = enemyUnit.myDataRef.skills.Count - 1; i >= 0; i--)
                {
                    if (enemyUnit.CurrentMP >= enemyUnit.myDataRef.skills[i].mpCost)
                    {
                        chosenSkill = enemyUnit.myDataRef.skills[i];
                        break;
                    }
                }

                yield return system.Actions.UseSkill(enemyUnit, targetHero, chosenSkill, playSpecialIntro: false);
            }

            system.IncrementTurnIndex();
            system.ProcessNextTurn();
        }

        public IEnumerator Exit()
        {
            yield return null;
        }
    }
}