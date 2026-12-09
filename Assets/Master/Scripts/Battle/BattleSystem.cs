using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Data;
using RPGTest.Interfaces;
using RPGTest.Core.Managers;
using RPGTest.UI.BattleUI;
using RPGTest.Battle.States;

namespace RPGTest.Battle
{
    public class BattleSystem : MonoBehaviour
    {
        [Header("Spawn Stations")]
        public Transform[] heroStations;
        public Transform[] enemyStations;

        [Header("Party Data")]
        public List<CharacterData> heroesToSpawnMockup;
        public List<CharacterData> enemiesToSpawnMockup;

        [Header("UI Targeting")]
        public GameObject targetButtonPrefab;
        public Transform targetCanvas;

        public List<BattleUnit> AllUnitsInBattle { get; set; } = new List<BattleUnit>();
        public int CurrentTurnIndex { get; set; } = 0;
        public SkillData SelectedSkill { get; set; } = null;
        public ItemData SelectedItem { get; set; } = null;

        [Header("UI for Victory & Losing")]
        public BattleVictoryUI victoryUI;
        public BattleLoseUI loseUI;

        private IBattleState currentState;
        private bool isTransitioning = false;

        public BattleCinematicManager FX => ServiceLocator.Current.Get<BattleCinematicManager>();
        public BattleActionManager Actions => ServiceLocator.Current.Get<BattleActionManager>();

        private void Start()
        {
            if (ServiceLocator.Current.TryGet(out BattleActionManager actionManager))
            {
                actionManager.Initialize(this);
            }

            ChangeState(new BattleSetupState(this));
        }

        public void ChangeState(IBattleState newState)
        {
            if (isTransitioning) return;

            StartCoroutine(TransitionToState(newState));
        }

        private IEnumerator TransitionToState(IBattleState newState)
        {
            isTransitioning = true;

            if (currentState != null)
            {
                yield return StartCoroutine(currentState.Exit());
            }

            currentState = newState;

            isTransitioning = false; 

            yield return StartCoroutine(currentState.Enter());
        }

        public void ProcessNextTurn()
        {
            int aliveEnemies = AllUnitsInBattle.FindAll(unit => !unit.isPlayerTeam && unit.CurrentHP > 0).Count;
            int aliveHeroes = AllUnitsInBattle.FindAll(unit => unit.isPlayerTeam && unit.CurrentHP > 0).Count;

            if (aliveEnemies <= 0)
            {
                ChangeState(new BattleVictoryState(this));
                return;
            }
            if (aliveHeroes <= 0)
            {
                ChangeState(new BattleLoseState(this));
                return;
            }

            BattleUnit nextUnit = AllUnitsInBattle[CurrentTurnIndex];

            while (nextUnit.CurrentHP <= 0)
            {
                IncrementTurnIndex();
                nextUnit = AllUnitsInBattle[CurrentTurnIndex];
            }

            if (nextUnit.isPlayerTeam)
            {
                ChangeState(new PlayerTurnState(this, nextUnit));
            }
            else
            {
                ChangeState(new EnemyTurnState(this, nextUnit));
            }
        }

        public void IncrementTurnIndex()
        {
            CurrentTurnIndex++;
            if (CurrentTurnIndex >= AllUnitsInBattle.Count)
            {
                CurrentTurnIndex = 0;
            }
        }

        public void OnClickAttackOption(SkillData skill)
        {
            if (currentState is PlayerTurnState playerTurn)
            {
                playerTurn.CreateTargetButtons(skill);
            }
        }

        public void OnTargetSelected(BattleUnit targetEnemy)
        {
            if (currentState is PlayerTurnState playerTurn)
            {
                playerTurn.SelectTarget(targetEnemy);
            }
        }

        public void OnClickItemOption(ItemData item)
        {
            SelectedItem = item;
            if (currentState is PlayerTurnState playerTurn)
            {
                playerTurn.CreateTargetButtonsForHeroes();
            }
        }

        public void OnHeroTargetSelected(BattleUnit targetHero)
        {
            if (currentState is PlayerTurnState playerTurn)
            {
                playerTurn.ExecuteItemToTarget(targetHero);
            }
        }
    }
}