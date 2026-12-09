using UnityEngine;

namespace RPGTest.Core
{
    public static class AnimParams
    {
        public static readonly int IsWalking = Animator.StringToHash("IsWalking");
        public static readonly int IsAttacking = Animator.StringToHash("IsAttacking");
        public static readonly int IsSpecialAttacking = Animator.StringToHash("IsSpecialAttacking");
        public static readonly int IsDead = Animator.StringToHash("IsDead");
        public static readonly int Hit = Animator.StringToHash("Hit");
        public static readonly int Block = Animator.StringToHash("Block");
        public static readonly int Parry = Animator.StringToHash("Parry");
    }
}
