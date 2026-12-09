using UnityEngine;

namespace RPGTest.Data 
{
    public enum SkillCategory { NormalAttack, SpecialSkill }

    [CreateAssetMenu(fileName = "New Skill", menuName = "RPG/Skill Data")]
    public class SkillData : ScriptableObject
    {
        [Header("Skill Profile")]
        public string skillName;
        public SkillCategory category;
        public AttackStyle attackStyle;
        
        [Header("Stats")]
        public int mpCost = 0;
        public float damageMultiplier = 1f; 
        public int hitCount = 1;
        public float qteTimeWindow = 1.5f; 

        [Header("Visuals & Audio")]
        public GameObject projectilePrefab; 
        public GameObject castVFX; 
        public AudioClip castSFX;
        public GameObject hitVFX;           
        public AudioClip hitSFX;
        
        [Header("Cinematic")]
        public GameObject cutInPrefab;     
        public AudioClip cutInSFX;
    }
}