using UnityEngine;
using TMPro;
using System.Collections;

using RPGTest.Architecture;

namespace RPGTest.UI.BattleUI 
{
    [RequireComponent(typeof(ObjectPooling))]
    public class DamagePopup : MonoBehaviour
    {
        [Header("UI Reference")]
        public TMP_Text textMesh;

        [Header("Animation Timings")]
        public float lifetime = 1f;
        public float fadeSpeed = 3f;

        [Header("Juice Settings (Bouncing & Arc)")]
        public float popVelocityY = 4f;
        public float popVelocityXRange = 2f;
        public float gravity = 8f;
        public float maxScale = 1.6f;
        public float scaleSpeed = 12f;

        private Color textColor;
        private ObjectPooling pooler;
        private Vector3 velocity;

        private void Awake()
        {
            pooler = GetComponent<ObjectPooling>();
        }

        public void Setup(int damageAmount)
        {
            textMesh.text = damageAmount.ToString();
            
            textColor = textMesh.color;
            textColor.a = 1f;
            textMesh.color = textColor;

            transform.localScale = Vector3.zero;

            float randomX = Random.Range(-popVelocityXRange, popVelocityXRange);
            velocity = new Vector3(randomX, popVelocityY, 0);

            // Mulai animasi
            StartCoroutine(AnimatePopup());
        }

        private IEnumerator AnimatePopup()
        {
            float timer = 0;
            
            while (timer < lifetime)
            {
                transform.position += velocity * Time.deltaTime;
                velocity.y -= gravity * Time.deltaTime;

                if (timer < 0.2f)
                {
                    transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * maxScale, scaleSpeed * Time.deltaTime);
                }
                else
                {
                    transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, (scaleSpeed / 2f) * Time.deltaTime);
                }

                if (timer > lifetime / 2f)
                {
                    textColor.a -= fadeSpeed * Time.deltaTime;
                    textMesh.color = textColor;
                }

                timer += Time.deltaTime;
                yield return null;
            }

            if (pooler != null) 
            {
                pooler.ReleaseBackToPool();
            }
            else 
            {
                Destroy(gameObject);
            }
        }

        public void SetupText(string message, Color textColorOverride)
        {
            textMesh.text = message;
            
            textColor = textColorOverride;
            textColor.a = 1f;
            textMesh.color = textColor;

            transform.localScale = Vector3.zero;

            float randomX = Random.Range(-popVelocityXRange, popVelocityXRange);
            velocity = new Vector3(randomX, popVelocityY, 0);

            StartCoroutine(AnimatePopup());
        }
    }
}