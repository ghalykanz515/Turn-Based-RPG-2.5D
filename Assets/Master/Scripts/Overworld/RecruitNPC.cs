using UnityEngine;
using Fungus;

using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Data;

namespace RPGTest.Overworld 
{
    public class RecruitNPC : NPCInteractable 
    {
        public CharacterData characterData;
        public bool isRecruitable = false;
    
        protected override void Start() 
        {
            base.Start();
            
            if (isRecruitable && characterData != null && ServiceLocator.Current.TryGet(out PartyService party))
            {
                if (party.Contains(characterData))
                {
                    if (!gameObject.name.Contains("_ActivePrefab")) Destroy(gameObject);
                    else { Destroy(GetComponent<Flowchart>()); Destroy(this); }
                }
            }
        }
    
        public void RecruitToParty()
        {
            if (ServiceLocator.Current.TryGet(out PartyService party))
            {
                party.Add(characterData);
            }

            PartyFollower followerScript = GetComponent<PartyFollower>();
    
            if (followerScript != null)
            {
                followerScript.enabled = true;
                followerScript.targetToFollow = GameObject.FindGameObjectWithTag("Player").transform;
            }
    
            if (flowchart != null)
            {
                Destroy(flowchart.gameObject);
            }
    
            Destroy(this);
        }
    }
}