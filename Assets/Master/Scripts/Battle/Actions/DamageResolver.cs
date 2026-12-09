using UnityEngine;
using RPGTest.Data;

namespace RPGTest.Battle.Actions
{
    public static class DamageResolver
    {
        public static int HitCount(SkillData skill) => Mathf.Max(1, skill.hitCount);

        public static int DamagePerHit(BattleUnit attacker, SkillData skill)
        {
            int totalDamage = Mathf.RoundToInt(attacker.AttackPower * skill.damageMultiplier);
            return Mathf.Max(1, totalDamage / HitCount(skill));
        }
    }
}
