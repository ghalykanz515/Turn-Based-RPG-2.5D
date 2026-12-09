using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Core.Managers;
using RPGTest.UI.BattleUI;

namespace RPGTest.Battle.Actions
{
    public class MeleeAttack : IAttackAction
    {
        private const float StandOffDistance = 1.5f;

        public IEnumerator Execute(AttackContext ctx)
        {
            BattleUnit attacker = ctx.Attacker;
            BattleUnit target = ctx.Target;

            float offsetX = attacker.isPlayerTeam ? -StandOffDistance : StandOffDistance;
            Vector3 attackPosition = target.transform.position + new Vector3(offsetX, 0, 0);

            List<QTEResult> defenseResults = new List<QTEResult>();
            yield return DefenseResolver.RunQTEs(ctx, defenseResults, () =>
            {
                if (!BattleMotion.StepTowards(attacker.transform, attackPosition)) ctx.StartAttackAnimation();
            });

            yield return BattleMotion.MoveTo(attacker.transform, attackPosition);

            int hitIndex = 0;
            int damagePerHit = ctx.DamagePerHit;

            yield return ctx.PlayAttackAnimation(() =>
            {
                QTEResult defense = hitIndex < defenseResults.Count ? defenseResults[hitIndex] : QTEResult.Failed;

                AudioManager.TryPlaySFX(ctx.Skill.castSFX);
                ctx.FX.SpawnVFX(ctx.Skill.hitVFX, target.HitPoint);
                AudioManager.TryPlaySFX(ctx.Skill.hitSFX);

                DefenseResolver.ApplyHit(ctx, damagePerHit, defense);
                hitIndex++;
            });

            yield return new WaitForSeconds(0.2f);
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition);
            yield return new WaitForSeconds(0.3f);
        }
    }
}
