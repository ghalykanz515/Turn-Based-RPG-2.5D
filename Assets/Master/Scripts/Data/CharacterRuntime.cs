using System;
using UnityEngine;

namespace RPGTest.Data
{
    [Serializable]
    public class CharacterRuntime
    {
        [SerializeField] private CharacterData data;
        [SerializeField] private int level;
        [SerializeField] private int maxHP;
        [SerializeField] private int maxMP;
        [SerializeField] private int attackPower;
        [SerializeField] private int speed;
        [SerializeField] private int currentHP;
        [SerializeField] private int currentMP;

        public CharacterData Data { get { return data; } }
        public string Name { get { return data.characterName; } }

        public int Level { get { return level; } }
        public int MaxHP { get { return maxHP; } }
        public int MaxMP { get { return maxMP; } }
        public int AttackPower { get { return attackPower; } }
        public int Speed { get { return speed; } }
        public int CurrentHP { get { return currentHP; } }
        public int CurrentMP { get { return currentMP; } }

        public bool IsDowned { get { return currentHP <= 0; } }

        public int UpgradeCost { get { return data.upgradeCostPerLevel * level; } }

        private CharacterRuntime() { }

        public CharacterRuntime(CharacterData data)
        {
            this.data = data != null ? data : throw new ArgumentNullException(nameof(data));

            level = data.level;
            maxHP = data.maxHP;
            maxMP = data.maxMP;
            attackPower = data.attackPower;
            speed = data.speed;

            currentHP = maxHP;
            currentMP = 0;
        }

        public void TakeDamage(int amount)
        {
            currentHP = Mathf.Max(0, currentHP - Mathf.Max(0, amount));
        }

        public void Heal(int amount)
        {
            currentHP = Mathf.Min(maxHP, currentHP + Mathf.Max(0, amount));
        }

        public void GainMP(int amount)
        {
            currentMP = Mathf.Min(maxMP, currentMP + Mathf.Max(0, amount));
        }

        public void SpendMP(int amount)
        {
            currentMP = Mathf.Max(0, currentMP - Mathf.Max(0, amount));
        }

        public void RestoreFull()
        {
            currentHP = maxHP;
            currentMP = maxMP;
        }

        public void Revive()
        {
            currentHP = maxHP;
            currentMP = 0;
        }

        public void LevelUp()
        {
            level++;
            maxHP += data.hpPerLevel;
            maxMP += data.mpPerLevel;
            attackPower += data.attackPerLevel;
            RestoreFull();
        }
    }
}
