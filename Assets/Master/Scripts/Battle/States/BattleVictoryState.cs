using System.Collections;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Interfaces;
using RPGTest.Core.Services;

namespace RPGTest.Battle.States 
{
    public class BattleVictoryState : IBattleState
    {
        private readonly BattleSystem system;

        public BattleVictoryState(BattleSystem system)
        {
            this.system = system;
        }

        public IEnumerator Enter()
        {
            yield return new WaitForSeconds(1.5f); 

            int totalGoldReward = 0;

            foreach (BattleUnit unit in system.AllUnitsInBattle)
            {
                if (!unit.isPlayerTeam && unit.myDataRef != null)
                {
                    totalGoldReward += unit.myDataRef.rewardGold;
                }
            }

            if (ServiceLocator.Current.TryGet(out Wallet wallet))
            {
                wallet.Add(totalGoldReward);
            }

            if (system.victoryUI != null)
            {
                system.victoryUI.ShowVictory(totalGoldReward);
            }
            else if (ServiceLocator.Current.TryGet(out EncounterService encounters))
            {
                encounters.ReturnToOverworld();
            }
        }

        public IEnumerator Exit()
        {
            yield return null;
        }
    }
}