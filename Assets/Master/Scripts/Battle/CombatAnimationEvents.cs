using UnityEngine;

namespace RPGTest.Battle
{
    public class CombatAnimationEvents : MonoBehaviour
    {
        [Header("Unit Reference")]
        public BattleUnit myUnit;

        public void OnHitTarget()
        {
            if (myUnit != null)
            {
                myUnit.ExecuteHitEvent();
            }
        }

        public void OnAttackFinished()
        {
            if (myUnit != null)
            {
                myUnit.ExecuteAnimationFinishedEvent();
            }
        }
    }
}