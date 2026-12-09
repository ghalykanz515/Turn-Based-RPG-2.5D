using System.Collections.Generic;
using UnityEngine;

using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Data;

namespace RPGTest.Overworld 
{
    public class EnemyOverworld : MonoBehaviour
    {
        [Header("Enemy ID")]
        public string uniqueEnemyID;

        [Header("Enemy Troops Data")]
        public List<CharacterData> enemyTroops = new List<CharacterData>();

        private void Awake()
        {
            if (ServiceLocator.Current.TryGet(out WorldProgress progress))
            {
                if (progress.IsEnemyDefeated(uniqueEnemyID))
                {
                    gameObject.SetActive(false); 
                    Destroy(gameObject);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (!ServiceLocator.Current.TryGet(out EncounterService encounters)) return;
                if (encounters.IsOnCooldown) return;

                if (ServiceLocator.Current.TryGet(out WorldProgress progress))
                {
                    progress.MarkEnemyDefeated(uniqueEnemyID);
                }

                encounters.EnterBattle(enemyTroops, other.transform.position);
            }
        }
    }
}