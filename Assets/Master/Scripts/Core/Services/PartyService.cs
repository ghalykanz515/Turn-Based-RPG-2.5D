using System.Collections.Generic;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Core.Events;
using RPGTest.Data;

namespace RPGTest.Core.Services
{
    public class PartyService
    {
        private readonly List<CharacterRuntime> members = new List<CharacterRuntime>();

        public IReadOnlyList<CharacterRuntime> Members 
        { 
            get { return members; } 
        } 

        public bool Contains(CharacterData hero)
        {
            return members.Exists(member => member.Data == hero);
        }

        public void Reset(IEnumerable<CharacterData> startingMembers)
        {
            members.Clear();
            
            foreach (CharacterData hero in startingMembers)
            {
                if (hero != null) members.Add(new CharacterRuntime(hero));
            }
            
            NotifyChanged();
        }

        public void Add(CharacterData hero)
        {
            if (hero == null || Contains(hero)) return;

            members.Add(new CharacterRuntime(hero));
            Debug.Log($"[Party] {hero.characterName} recruited!");
            NotifyChanged();
        }

        public void HealAll()
        {
            foreach (CharacterRuntime member in members)
            {
                member.RestoreFull();
            }

            NotifyChanged();
        }

        public void LevelUp(CharacterRuntime member)
        {
            if (member == null || !members.Contains(member)) return;

            member.LevelUp();
            NotifyChanged();
        }

        private static void NotifyChanged()
        {
            EventBus<PartyUpdatedEvent>.Publish(new PartyUpdatedEvent());
        }
    }
}
