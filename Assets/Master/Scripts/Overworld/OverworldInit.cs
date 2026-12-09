using UnityEngine;

using RPGTest.Architecture;
using RPGTest.Core.Services;
using RPGTest.Data;

namespace RPGTest.Overworld 
{
    public class OverworldInit : MonoBehaviour
    {
        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player == null) return;

            if (ServiceLocator.Current.TryGet(out EncounterService encounters) && encounters.HasReturnPosition)
            {
                player.transform.position = encounters.ReturnPosition;
            }

            if (ServiceLocator.Current.TryGet(out PartyService party))
            {
                for (int i = 1; i < party.Members.Count; i++)
                {
                    CharacterData data = party.Members[i].Data;
                    if (data.overworldPrefab != null)
                    {
                        Vector3 spawnPos = player.transform.position;

                        float offsetX = (i % 2 == 0 ? 1f : -1f) * (i * 0.5f); 
                        float offsetZ = -(i * 0.5f); 

                        spawnPos.x += offsetX;
                        spawnPos.z += offsetZ;
                        spawnPos.y += 1.0f;

                        GameObject follower = Instantiate(data.overworldPrefab, spawnPos, Quaternion.identity);
                        follower.name = data.characterName + "_ActivePrefab"; 

                        PartyFollower script = follower.GetComponent<PartyFollower>();

                        if (script != null) 
                        {
                            script.targetToFollow = player.transform; 
                        }
                    }
                }
            }
        }
    }
}