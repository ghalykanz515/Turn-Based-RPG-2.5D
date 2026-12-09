using System.Collections;
using UnityEngine;
using RPGTest.Core.Managers;

namespace RPGTest.Battle.Actions
{
    public class AoEAttack : IAttackAction
    {
        private const float CenterDistance = 4.5f;

        public IEnumerator Execute(AttackContext ctx)
        {
            BattleUnit attacker = ctx.Attacker;

            float centerX = attacker.isPlayerTeam ? CenterDistance : -CenterDistance;
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition + new Vector3(centerX, 0, 0));

            int damagePerHit = ctx.DamagePerHit;
            yield return ctx.PlayAttackAnimation(() =>
            {
                AudioManager.TryPlaySFX(ctx.Skill.castSFX);

                foreach (BattleUnit unit in ctx.BattleSystem.AllUnitsInBattle)
                {
                    if (unit.isPlayerTeam == attacker.isPlayerTeam || unit.IsDead) continue;

                    ctx.FX.SpawnVFX(ctx.Skill.hitVFX, unit.HitPoint);
                    unit.TakeDamage(damagePerHit);
                }

                AudioManager.TryPlaySFX(ctx.Skill.hitSFX);
            });

            yield return new WaitForSeconds(0.4f);
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition);
            yield return new WaitForSeconds(0.3f);
        }
    }
}
