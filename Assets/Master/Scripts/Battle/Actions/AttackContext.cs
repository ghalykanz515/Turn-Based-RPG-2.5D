using System;
using System.Collections;
using UnityEngine;
using RPGTest.Core;
using RPGTest.Data;

namespace RPGTest.Battle.Actions
{
    public class AttackContext
    {
        public BattleUnit Attacker { get; }
        public BattleUnit Target { get; }
        public SkillData Skill { get; }
        public BattleActionManager Actions { get; }
        public BattleSystem BattleSystem { get; }

        public BattleCinematicManager FX => Actions.FX;
        public bool IsSpecial => Skill.category == SkillCategory.SpecialSkill;
        public int HitCount => DamageResolver.HitCount(Skill);
        public int DamagePerHit => DamageResolver.DamagePerHit(Attacker, Skill);

        private int AttackAnimParam => IsSpecial ? AnimParams.IsSpecialAttacking : AnimParams.IsAttacking;
        private bool attackAnimationStarted;

        public AttackContext(BattleUnit attacker, BattleUnit target, SkillData skill, BattleActionManager actions, BattleSystem system)
        {
            Attacker = attacker;
            Target = target;
            Skill = skill;
            Actions = actions;
            BattleSystem = system;
        }

        public void StartAttackAnimation()
        {
            if (attackAnimationStarted || Attacker.animator == null) return;

            Attacker.animator.SetBool(AttackAnimParam, true);
            attackAnimationStarted = true;
        }

        public IEnumerator PlayAttackAnimation(Action onHit)
        {
            bool finished = false;
            Action onFinished = () => finished = true;

            Attacker.OnAnimationHit += onHit;
            Attacker.OnAnimationFinished += onFinished;

            StartAttackAnimation();
            yield return new WaitUntil(() => finished);

            Attacker.OnAnimationHit -= onHit;
            Attacker.OnAnimationFinished -= onFinished;

            if (Attacker.animator != null) Attacker.animator.SetBool(AttackAnimParam, false);
            attackAnimationStarted = false;
        }
    }
}
