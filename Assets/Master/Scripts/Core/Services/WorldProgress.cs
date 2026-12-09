using System.Collections.Generic;

namespace RPGTest.Core.Services
{
    public class WorldProgress
    {
        private readonly HashSet<string> defeatedEnemies = new HashSet<string>();
        private readonly HashSet<string> playedCutscenes = new HashSet<string>();
        
        public bool IsEnemyDefeated(string enemyId) 
        { 
            return !string.IsNullOrEmpty(enemyId) && defeatedEnemies.Contains(enemyId);
        }

        public void MarkEnemyDefeated(string enemyId)
        {
            if (!string.IsNullOrEmpty(enemyId)) defeatedEnemies.Add(enemyId);
        }

        public bool HasPlayedCutscene(string cutsceneId) 
        { 
            return playedCutscenes.Contains(cutsceneId ?? string.Empty);
        }

        public void MarkCutscenePlayed(string cutsceneId) 
        { 
            playedCutscenes.Add(cutsceneId ?? string.Empty);
        }

        public void Reset()
        {
            defeatedEnemies.Clear();
            playedCutscenes.Clear();
        }
    }
}
