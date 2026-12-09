using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Core;
using RPGTest.Core.Managers;
using RPGTest.Data;
using RPGTest.UI.BattleUI;

namespace RPGTest.Battle.Actions
{
    public static class DefenseResolver
    {
        private const float QteTimeScale = 0.2f;
        private const float DelayBetweenQTEs = 0.1f;

        public static bool CanBlock(CharacterData defender) => defender.defenseType == DefenseCapability.BlockOnly || defender.defenseType == DefenseCapability.BlockAndParry;

        public static bool CanParry(CharacterData defender) => defender.defenseType == DefenseCapability.ParryOnly || defender.defenseType == DefenseCapability.BlockAndParry;

        public static bool CanAttemptDefense(AttackContext ctx)
        {
            CharacterData defender = ctx.Target.myDataRef;

            return !ctx.Attacker.isPlayerTeam
                && ctx.Target.isPlayerTeam
                && ctx.Actions.qteUI != null
                && (CanBlock(defender) || CanParry(defender))
                && ctx.Target.CurrentMP >= defender.blockMPCost;
        }

        public static IEnumerator RunQTEs(AttackContext ctx, List<QTEResult> results, Action whileWaiting)
        {
            results.Clear();

            if (!CanAttemptDefense(ctx))
            {
                for (int i = 0; i < ctx.HitCount; i++) results.Add(QTEResult.Failed);
                yield break;
            }

            for (int i = 0; i < ctx.HitCount; i++)
            {
                QTEResult result = QTEResult.Failed;
                bool done = false;

                TimeScaleController.Request(ctx, QteTimeScale);

                bool isFirstHit = i == 0;
                ctx.Actions.StartCoroutine(ctx.Actions.qteUI.StartQTE(ctx.Attacker.transform, ctx.Skill.qteTimeWindow, isFirstHit, r =>
                {
                    result = r;
                    done = true;
                }));

                while (!done)
                {
                    whileWaiting?.Invoke();
                    yield return null;
                }

                TimeScaleController.Release(ctx);
                results.Add(result);

                if (i < ctx.HitCount - 1) yield return new WaitForSeconds(DelayBetweenQTEs);
            }
        }

        public static void ApplyHit(AttackContext ctx, int damage, QTEResult result)
        {
            BattleUnit target = ctx.Target;
            CharacterData defender = target.myDataRef;

            int finalDamage = damage;
            bool playHitAnimation = true;

            if (result == QTEResult.Parried && CanParry(defender) && target.CurrentMP >= defender.parryMPCost)
            {
                finalDamage = 0;
                playHitAnimation = false;
                target.UseMP(defender.parryMPCost);

                ctx.FX.SpawnTextPopup(target, "PARRY!", Color.cyan);
                if (target.animator != null) target.animator.SetTrigger(AnimParams.Parry);
                ctx.Actions.StartCoroutine(ctx.FX.TriggerParryCinematic(target, ctx.IsSpecial));
            }
            else if (result == QTEResult.Blocked && CanBlock(defender) && target.CurrentMP >= defender.blockMPCost)
            {
                finalDamage = Mathf.RoundToInt(finalDamage * defender.blockDamageDiscount);
                playHitAnimation = false;
                target.UseMP(defender.blockMPCost);

                AudioManager.TryPlaySFX(defender.blockSFX);
                ctx.FX.SpawnTextPopup(target, "BLOCK", Color.yellow);
                if (target.animator != null) target.animator.SetTrigger(AnimParams.Block);
                ctx.Actions.StartCoroutine(ctx.FX.TriggerBlockCinematic(ctx.IsSpecial));
            }

            target.TakeDamage(finalDamage, playHitAnimation);
        }
    }
}
