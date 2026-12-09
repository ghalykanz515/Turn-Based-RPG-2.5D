using System.Collections;
using UnityEngine;
using RPGTest.Core.Managers;

namespace RPGTest.Battle.Actions
{
    public class RangedAttack : IAttackAction
    {
        private const float StepForwardDistance = 2.5f;
        private const float ProjectileSpeed = 25f;

        public IEnumerator Execute(AttackContext ctx)
        {
            BattleUnit attacker = ctx.Attacker;

            float stepX = attacker.isPlayerTeam ? StepForwardDistance : -StepForwardDistance;
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition + new Vector3(stepX, 0, 0));

            int damagePerHit = ctx.DamagePerHit;
            yield return ctx.PlayAttackAnimation(() =>
            {
                ctx.Actions.StartCoroutine(ShootProjectile(ctx, damagePerHit));
            });

            yield return new WaitForSeconds(0.5f);
            yield return BattleMotion.MoveTo(attacker.transform, attacker.startPosition);
            yield return new WaitForSeconds(0.3f);
        }

        private static IEnumerator ShootProjectile(AttackContext ctx, int damage)
        {
            BattleUnit target = ctx.Target;

            AudioManager.TryPlaySFX(ctx.Skill.castSFX);

            if (ctx.Skill.projectilePrefab != null)
            {
                Vector3 targetPos = target.HitPoint;
                GameObject projectile = ctx.FX.SpawnPooled(ctx.Skill.projectilePrefab, ctx.Attacker.ProjectileOrigin, Quaternion.identity);

                Vector3 direction = (targetPos - projectile.transform.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                projectile.transform.rotation = Quaternion.Euler(0, 0, angle);

                while (projectile != null && projectile.activeInHierarchy && Vector3.Distance(projectile.transform.position, targetPos) > 0.1f)
                {
                    projectile.transform.position = Vector3.MoveTowards(projectile.transform.position, targetPos, ProjectileSpeed * Time.deltaTime);
                    yield return null;
                }

                BattleCinematicManager.Despawn(projectile);
            }

            if (target != null)
            {
                ctx.FX.SpawnVFX(ctx.Skill.hitVFX, target.HitPoint);
                AudioManager.TryPlaySFX(ctx.Skill.hitSFX);
                target.TakeDamage(damage);
            }
        }
    }
}
