using System.Collections;
using UnityEngine;

namespace RPGTest.Battle.Actions
{
    public static class BattleMotion
    {
        public const float MoveSpeed = 15f;

        public static bool StepTowards(Transform mover, Vector3 target, float speed = MoveSpeed)
        {
            if (Vector3.Distance(mover.position, target) <= 0.01f) return false;

            mover.position = Vector3.MoveTowards(mover.position, target, speed * Time.deltaTime);
            return true;
        }

        public static IEnumerator MoveTo(Transform mover, Vector3 target, float speed = MoveSpeed)
        {
            while (StepTowards(mover, target, speed))
            {
                yield return null;
            }

            mover.position = target;
        }
    }
}
