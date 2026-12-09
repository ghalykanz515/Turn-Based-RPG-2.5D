using System.Collections.Generic;
using UnityEngine;

namespace RPGTest.Data
{
    public enum AttackStyle { Melee, Ranged, Magic, Teleport, AoE }

    public enum DefenseCapability { None, BlockOnly, ParryOnly, BlockAndParry }

    [CreateAssetMenu(fileName = "New Character", menuName = "RPG/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Character Profile")]
        public string characterName;
        [Tooltip("Starting level.")]
        public int level = 1;

        [Space]
        [Header("Character UI Image")]
        public Sprite characterPortrait;
        public float rectPosX;
        public float rectPosY;
        public float rectWidth;
        public float rectHeight;

        [Header("Prefabs")]
        public GameObject battlePrefab;
        public GameObject overworldPrefab;

        [Header("Base Stats (at starting level)")]
        public int maxHP;
        public int maxMP;
        public int attackPower;
        public int speed;

        [Header("Level Up (shop upgrade)")]
        public int hpPerLevel = 20;
        public int mpPerLevel = 10;
        public int attackPerLevel = 5;
        [Tooltip("Upgrade cost = this × current level.")]
        public int upgradeCostPerLevel = 1000;

        [Header("Character Skills")]
        public List<SkillData> skills = new List<SkillData>();

        [Header("Reward (Enemy Only)")]
        public int rewardGold = 50;

        [Header("Defense Setting")]
        public DefenseCapability defenseType = DefenseCapability.BlockAndParry;
        public int blockMPCost = 5;
        public int parryMPCost = 10;
        public float blockDamageDiscount = 0.5f;

        [Space]
        public GameObject blockVFX;
        public AudioClip blockSFX;
        public GameObject parryVFX;
        public AudioClip parrySFX;
    }
}
