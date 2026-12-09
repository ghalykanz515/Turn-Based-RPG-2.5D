using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using System;

namespace RPGTest.UI.BattleUI 
{
    public enum QTEResult { Failed, Blocked, Parried }

    public class BattleQTEUI : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject qtePanel;
        public Slider timerSlider;
        public TMP_Text keyPromptText;

        [Header("QTE Settings")]
        public Vector3 offsetPosition = new Vector3(0, -1.5f, 0); // Di bawah kaki musuh
        
        private Camera mainCam;
        private Key requiredKey;
        private bool isWaitingForInput;
        private QTEResult result;

        private readonly Key[] randomKeys = { Key.A, Key.S, Key.D, Key.W, Key.Q, Key.E };

        private void Awake() 
        { 
            mainCam = Camera.main; 
            qtePanel.SetActive(false); 
        }

        public IEnumerator StartQTE(Transform targetTransform, float duration, bool isFirstHit, Action<QTEResult> onComplete)
        {
            qtePanel.SetActive(true);
            result = QTEResult.Failed;
            isWaitingForInput = true;

            requiredKey = isFirstHit ? Key.Space : randomKeys[UnityEngine.Random.Range(0, randomKeys.Length)];
            keyPromptText.text = isFirstHit ? "[SPACE]" : $"[{requiredKey}]";

            float timer = duration;
            timerSlider.maxValue = duration;

            bool wasPaused = false;

            while (timer > 0 && isWaitingForInput)
            {
                if (Time.timeScale <= 0f)
                {
                    wasPaused = true;
                    yield return null;
                    continue;
                }

                bool justResumed = wasPaused;
                wasPaused = false;

                timer -= Time.unscaledDeltaTime;
                timerSlider.value = timer;

                if (targetTransform != null)
                {
                    Vector3 screenPos = mainCam.WorldToScreenPoint(targetTransform.position + offsetPosition);
                    qtePanel.transform.position = screenPos;
                }

                Keyboard keyboard = justResumed ? null : Keyboard.current;

                if (keyboard != null && keyboard[requiredKey].wasPressedThisFrame)
                {
                    isWaitingForInput = false;
                    
                    float percent = timer / duration;
                    
                    if (percent > 0.3f && percent < 0.8f) 
                    {
                        result = QTEResult.Parried;
                    }

                    else 
                    {
                        result = QTEResult.Blocked; 
                    }
                }
                else if (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
                {
                    isWaitingForInput = false;
                    result = QTEResult.Failed;
                }

                yield return null;
            }

            qtePanel.SetActive(false);
            onComplete?.Invoke(result);
        }
    }
}