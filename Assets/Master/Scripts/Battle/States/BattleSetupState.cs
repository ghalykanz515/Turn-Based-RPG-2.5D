using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using RPGTest.Architecture;
using RPGTest.Data;
using RPGTest.Interfaces;
using RPGTest.Core.Services;

namespace RPGTest.Battle.States 
{
    public class BattleSetupState : IBattleState
    {
        private readonly BattleSystem system;
        
        public BattleSetupState(BattleSystem system)
        {
            this.system = system;
        }

        public IEnumerator Enter()
        {
            List<CharacterRuntime> heroesToSpawn = new List<CharacterRuntime>();
            IEnumerable<CharacterData> enemiesToSpawn = system.enemiesToSpawnMockup;

            if (ServiceLocator.Current.TryGet(out PartyService party))
            {
                heroesToSpawn.AddRange(party.Members);
            }

            if (ServiceLocator.Current.TryGet(out EncounterService encounters) && encounters.PendingEnemies.Count > 0)
            {
                enemiesToSpawn = encounters.PendingEnemies;
            }

            if (heroesToSpawn.Count == 0)
            {
                heroesToSpawn = system.heroesToSpawnMockup.Select(data => new CharacterRuntime(data)).ToList();
            }

            List<CharacterRuntime> enemyRuntimes = enemiesToSpawn.Select(data => new CharacterRuntime(data)).ToList();

            SpawnUnits(heroesToSpawn, system.heroStations, true);
            SpawnUnits(enemyRuntimes, system.enemyStations, false);

            system.AllUnitsInBattle = system.AllUnitsInBattle.OrderByDescending(u => u.Speed).ToList();

            yield return new WaitForSeconds(1.5f);

            system.ProcessNextTurn();
        }

        public IEnumerator Exit()
        {
            yield return null;
        }

        private void SpawnUnits(List<CharacterRuntime> characters, Transform[] stations, bool isPlayerTeam)
        {
            for (int i = 0; i < characters.Count; i++)
            {
                if (i >= stations.Length) break;

                GameObject go = Object.Instantiate(characters[i].Data.battlePrefab, stations[i].position, Quaternion.identity);
                BattleUnit unit = go.GetComponent<BattleUnit>();

                if (unit == null) continue;

                unit.SetupUnit(characters[i], isPlayerTeam, system);
                system.AllUnitsInBattle.Add(unit);
            }
        }
    }
}