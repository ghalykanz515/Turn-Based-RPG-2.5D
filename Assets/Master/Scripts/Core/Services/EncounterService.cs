using System.Collections.Generic;
using UnityEngine;
using RPGTest.Data;

namespace RPGTest.Core.Services
{
    public class EncounterService
    {
        private const float ReturnCooldownSeconds = 1f;

        private readonly List<CharacterData> pendingEnemies = new List<CharacterData>();
        private float cooldownEndTime = -1f;

        public IReadOnlyList<CharacterData> PendingEnemies => pendingEnemies;

        public bool HasReturnPosition { get; private set; }
        public Vector3 ReturnPosition { get; private set; }

        public bool IsOnCooldown
        {
            get
            {
                return Time.time < cooldownEndTime;
            }
        }

        public void EnterBattle(IEnumerable<CharacterData> enemies, Vector3 playerPosition)
        {
            pendingEnemies.Clear();
            pendingEnemies.AddRange(enemies);

            ReturnPosition = playerPosition;
            HasReturnPosition = true;

            SceneLoader.LoadBattle();
        }

        public void ReturnToOverworld()
        {
            pendingEnemies.Clear();
            cooldownEndTime = Time.time + ReturnCooldownSeconds;

            SceneLoader.LoadOverworld();
        }

        public void Reset()
        {
            pendingEnemies.Clear();
            HasReturnPosition = false;
            ReturnPosition = Vector3.zero;
            cooldownEndTime = -1f;
        }
    }
}
