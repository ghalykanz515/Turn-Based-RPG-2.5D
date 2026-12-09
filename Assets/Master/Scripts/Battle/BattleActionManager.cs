using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPGTest.Architecture;
using RPGTest.Battle.Actions;
using RPGTest.Data;
using RPGTest.UI.BattleUI;

namespace RPGTest.Battle
{
    public class BattleActionManager : MonoBehaviour
    {
        [Header("QTE Active Defense")]
        public BattleQTEUI qteUI;

        [Header("Rules")]
        [SerializeField] private int mpGainOnNormalSkill = 20;

        private BattleSystem system;
        private Dictionary<AttackStyle, IAttackAction> attackActions;

        public BattleCinematicManager FX => ServiceLocator.Current.Get<BattleCinematicManager>();

        private void Awake()
        {
            ServiceLocator.Current.Register<BattleActionManager>(this);

            attackActions = new Dictionary<AttackStyle, IAttackAction>
            {
                { AttackStyle.Melee, new MeleeAttack() },
                { AttackStyle.Ranged, new RangedAttack() },
                { AttackStyle.Magic, new MagicAttack() },
                { AttackStyle.Teleport, new TeleportAttack() },
                { AttackStyle.AoE, new AoEAttack() },
            };
        }

        private void OnDestroy()
        {
            ServiceLocator.Current.Unregister<BattleActionManager>(this);
        }

        public void Initialize(BattleSystem battleSystem) { system = battleSystem; }

        public IEnumerator UseSkill(BattleUnit attacker, BattleUnit target, SkillData skill, bool playSpecialIntro)
        {
            AttackContext ctx = new AttackContext(attacker, target, skill, this, system);

            attacker.UseMP(skill.mpCost);

            if (ctx.IsSpecial)
            {
                if (playSpecialIntro) yield return FX.PlaySpecialIntro(attacker, skill);
                StartCoroutine(FX.FadeSpecialDimOverlay(true));
            }

            if (attackActions.TryGetValue(skill.attackStyle, out IAttackAction action))
            {
                yield return action.Execute(ctx);
            }
            else
            {
                Debug.LogWarning($"[BattleActionManager] No attack action for style {skill.attackStyle} ({skill.skillName}).");
            }

            if (ctx.IsSpecial)
            {
                StartCoroutine(FX.FadeSpecialDimOverlay(false));
            }
            else
            {
                attacker.GainMP(mpGainOnNormalSkill);
            }
        }
    }
}
