using UnityEngine;
using System;

namespace RPGTest.Architecture
{
    public class ObjectPooling : MonoBehaviour
    {
        private Action<GameObject> returnToPoolAction;

        public void Initialize(Action<GameObject> onRelease)
        {
            returnToPoolAction = onRelease;
        }

        public void ReleaseBackToPool()
        {
            if (returnToPoolAction != null)
            {
                returnToPoolAction.Invoke(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}