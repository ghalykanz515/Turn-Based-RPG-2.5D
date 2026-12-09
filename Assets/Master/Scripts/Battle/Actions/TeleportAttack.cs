using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Core.Managers;
using RPGTest.UI.BattleUI;

namespace RPGTest.Battle.Actions
{
    public class TeleportAttack : IAttackAction
    {
        private const float BehindDistance = 1.5f;
        private const float BlinkDelay = 0.15f;
        private static readonly Vector3 HiddenOffset = new Vector3(0, -999f, 0);

        public IEnumerator Execute(AttackContext ctx)
        {
            BattleUnit attacker = ctx.Attacker;
            BattleUnit target = ctx.Target;
            Transform body = attacker.transform;

            Vector3 homePosition = attacker.startPosition;
            Vector3 homeScale = body.localScale;

            float offsetX = attacker.isPlayerTeam ? BehindDistance : -BehindDistance;
            Vector3 attackPosition = target.transform.position + new Vector3(offsetX, 0, 0);

            ctx.FX.SpawnVFX(ctx.Skill.castVFX, body.position);
            AudioManager.TryPlaySFX(ctx.Skill.castSFX);
            yield return Blink(body, homePosition);

            body.position = attackPosition;
            body.localScale = new Vector3(-homeScale.x, homeScale.y, homeScale.z);
            ctx.FX.SpawnVFX(ctx.Skill.castVFX, body.position);
            yield return new WaitForSeconds(BlinkDelay);

            List<QTEResult> defenseResults = new List<QTEResult>();
            yield return DefenseResolver.RunQTEs(ctx, defenseResults, ctx.StartAttackAnimation);

            int hitIndex = 0;
            int damagePerHit = ctx.DamagePerHit;

            yield return ctx.PlayAttackAnimation(() =>
            {
                QTEResult defense = hitIndex < defenseResults.Count ? defenseResults[hitIndex] : QTEResult.Failed;

                ctx.FX.SpawnVFX(ctx.Skill.hitVFX, target.HitPoint);
                AudioManager.TryPlaySFX(ctx.Skill.hitSFX);

                DefenseResolver.ApplyHit(ctx, damagePerHit, defense);
                hitIndex++;
            });

            yield return new WaitForSeconds(BlinkDelay);

            ctx.FX.SpawnVFX(ctx.Skill.castVFX, body.position);
            yield return Blink(body, homePosition);

            body.position = homePosition;
            body.localScale = homeScale;
            ctx.FX.SpawnVFX(ctx.Skill.castVFX, body.position);

            yield return new WaitForSeconds(0.3f);
        }

        private static IEnumerator Blink(Transform body, Vector3 homePosition)
        {
            body.position = new Vector3(homePosition.x, HiddenOffset.y, homePosition.z);
            yield return new WaitForSeconds(BlinkDelay);
        }
    }
}
