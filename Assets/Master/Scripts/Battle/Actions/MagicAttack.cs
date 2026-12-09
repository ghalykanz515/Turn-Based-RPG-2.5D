using System.Collections;
using UnityEngine;
using RPGTest.Core.Managers;

namespace RPGTest.Battle.Actions
{
    public class MagicAttack : IAttackAction
    {
        private const float StepForwardDistance = 2.5f;

        public IEnumerator Execute(AttackContext ctx)
        {
            BattleUnit attacker = ctx.Attacker;

            float stepX = attacker.isPlayerTeam ? StepForwardDistance : -StepForwardDistance;
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition + new Vector3(stepX, 0, 0));

            int damagePerHit = ctx.DamagePerHit;
            yield return ctx.PlayAttackAnimation(() => HitTarget(ctx, damagePerHit));

            yield return new WaitForSeconds(0.4f);
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition);
            yield return new WaitForSeconds(0.3f);
        }

        private static void HitTarget(AttackContext ctx, int damage)
        {
            BattleUnit target = ctx.Target;

            AudioManager.TryPlaySFX(ctx.Skill.castSFX);
            if (target == null) return;

            GameObject effect = ctx.Skill.hitVFX != null ? ctx.Skill.hitVFX : ctx.Skill.projectilePrefab;
            ctx.FX.SpawnVFX(effect, target.HitPoint);

            AudioManager.TryPlaySFX(ctx.Skill.hitSFX);
            target.TakeDamage(damage);
        }
    }
}
