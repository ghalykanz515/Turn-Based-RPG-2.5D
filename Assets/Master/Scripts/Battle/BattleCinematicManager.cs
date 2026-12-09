using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using RPGTest.Architecture;
using RPGTest.Core;
using RPGTest.Core.Events;
using RPGTest.Core.Managers;
using RPGTest.Data;
using RPGTest.UI.BattleUI;

namespace RPGTest.Battle
{
    public class BattleCinematicManager : MonoBehaviour
    {
        [Header("Damage Pop Up")]
        public GameObject damagePopupPrefab;

        [Header("Juice: Parry Cinematic")]
        public Material vintageMaterial;
        public Transform mainCameraTransform;

        [Header("Cinematic UI")]
        public Transform cutInContainer;
        public CanvasGroup specialDimOverlay;
        public float dimFadeSpeed = 5f;

        [Header("Skybox Dimming")]
        public float dimmedSkyboxExposure = 0.3f;
        private float originalSkyboxExposure = 1f;
        private Material skyboxMatInstance;

        private const float ParryTimeScale = 0.05f;
        private const float ParryShakeDuration = 0.6f;
        private const float ParryShakeStrength = 0.4f;
        private static readonly Vector3 PopupOffset = new Vector3(0, 1.5f, 0);
        private static readonly Vector3 CastEffectOffset = new Vector3(0, -1.5f, 0);

        private readonly object parryTimeScaleKey = new object();

        private void Awake()
        {
            ServiceLocator.Current.Register<BattleCinematicManager>(this);
        }

        private void OnDestroy()
        {
            ServiceLocator.Current.Unregister<BattleCinematicManager>(this);
            TimeScaleController.Release(parryTimeScaleKey);
        }

        private void OnEnable()
        {
            EventBus<UnitDamagedEvent>.Subscribe(OnUnitDamaged);
        }

        private void OnDisable()
        {
            EventBus<UnitDamagedEvent>.Unsubscribe(OnUnitDamaged);
        }

        private void Start()
        {
            if (RenderSettings.skybox != null)
            {
                skyboxMatInstance = new Material(RenderSettings.skybox);
                RenderSettings.skybox = skyboxMatInstance;

                if (skyboxMatInstance.HasProperty("_Exposure"))
                {
                    originalSkyboxExposure = skyboxMatInstance.GetFloat("_Exposure");
                }
            }

            if (vintageMaterial != null) vintageMaterial.SetFloat("_Intensity", 0f);
        }

        public GameObject SpawnPooled(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;

            return ServiceLocator.Current.TryGet(out ObjectPoolManager pool)
                ? pool.GetObject(prefab, position, rotation)
                : Instantiate(prefab, position, rotation);
        }

        public static void Despawn(GameObject instance)
        {
            if (instance == null) return;

            ObjectPooling pooled = instance.GetComponent<ObjectPooling>();
            if (pooled != null) pooled.ReleaseBackToPool();
            else Destroy(instance);
        }

        public void SpawnVFX(GameObject prefab, Vector3 position)
        {
            GameObject instance = SpawnPooled(prefab, position, Quaternion.identity);
            if (instance != null) StartCoroutine(AutoReleaseVFXCoroutine(instance));
        }

        private IEnumerator AutoReleaseVFXCoroutine(GameObject vfxInstance)
        {
            float delay = 1.0f;
            ParticleSystem ps = vfxInstance.GetComponentInChildren<ParticleSystem>();
            if (ps != null) delay = ps.main.duration;

            yield return new WaitForSeconds(delay);

            if (vfxInstance != null && vfxInstance.activeInHierarchy)
            {
                Despawn(vfxInstance);
            }
        }

        private void OnUnitDamaged(UnitDamagedEvent eventData)
        {
            DamagePopup popup = SpawnPopup(eventData.PopupPosition);
            if (popup != null) popup.Setup(eventData.Amount);
        }

        public void SpawnTextPopup(BattleUnit target, string text, Color color)
        {
            DamagePopup popup = SpawnPopup(target.transform.position + PopupOffset);
            if (popup != null) popup.SetupText(text, color);
        }

        private DamagePopup SpawnPopup(Vector3 position)
        {
            GameObject popupObj = SpawnPooled(damagePopupPrefab, position, Quaternion.identity);
            return popupObj != null ? popupObj.GetComponent<DamagePopup>() : null;
        }

        public IEnumerator PlaySpecialIntro(BattleUnit caster, SkillData skill)
        {
            AudioManager.TryPlaySFX(skill.castSFX);
            SpawnVFX(skill.castVFX, caster.transform.position + CastEffectOffset);

            if (skill.cutInPrefab == null)
            {
                yield return new WaitForSeconds(1.0f);
                yield break;
            }

            AudioManager.TryPlaySFX(skill.cutInSFX);

            GameObject cutIn = SpawnPooled(skill.cutInPrefab, Vector3.zero, Quaternion.identity);
            cutIn.transform.SetParent(cutInContainer, false);
            cutIn.transform.localPosition = Vector3.zero;

            PlayableDirector director = cutIn.GetComponent<PlayableDirector>();
            if (director != null)
            {
                director.Play();
                yield return new WaitForSeconds((float)director.duration);
            }
            else
            {
                yield return new WaitForSeconds(1.0f);
            }

            Despawn(cutIn);
        }

        public IEnumerator FadeSpecialDimOverlay(bool show)
        {
            float targetAlpha = show ? 0.7f : 0f;
            float targetExposure = show ? dimmedSkyboxExposure : originalSkyboxExposure;

            bool hasSkybox = skyboxMatInstance != null && skyboxMatInstance.HasProperty("_Exposure");

            while (true)
            {
                bool isAlphaDone = true;
                bool isExposureDone = true;

                if (specialDimOverlay != null)
                {
                    specialDimOverlay.alpha = Mathf.MoveTowards(specialDimOverlay.alpha, targetAlpha, dimFadeSpeed * Time.unscaledDeltaTime);
                    if (Mathf.Abs(specialDimOverlay.alpha - targetAlpha) > 0.01f) isAlphaDone = false;
                }

                if (hasSkybox)
                {
                    float currentExp = skyboxMatInstance.GetFloat("_Exposure");
                    float expSpeed = Mathf.Abs(originalSkyboxExposure - dimmedSkyboxExposure) * dimFadeSpeed;

                    skyboxMatInstance.SetFloat("_Exposure", Mathf.MoveTowards(currentExp, targetExposure, expSpeed * Time.unscaledDeltaTime));
                    if (Mathf.Abs(currentExp - targetExposure) > 0.01f) isExposureDone = false;
                }

                if (isAlphaDone && isExposureDone) break;
                yield return null;
            }

            if (specialDimOverlay != null) specialDimOverlay.alpha = targetAlpha;
            if (hasSkybox) skyboxMatInstance.SetFloat("_Exposure", targetExposure);
        }

        public IEnumerator TriggerParryCinematic(BattleUnit defender, bool isSpecialAttack)
        {
            AudioManager.TryPlaySFX(defender.myDataRef.parrySFX);
            SpawnVFX(defender.myDataRef.parryVFX, defender.HitPoint);

            TimeScaleController.Request(parryTimeScaleKey, ParryTimeScale);
            if (vintageMaterial != null) vintageMaterial.SetFloat("_Intensity", 1f);

            if (!isSpecialAttack) StartCoroutine(FadeSpecialDimOverlay(true));

            Transform camToShake = mainCameraTransform != null ? mainCameraTransform : Camera.main.transform;
            Vector3 originalCamPos = camToShake.position;

            float shakeTimer = ParryShakeDuration;
            while (shakeTimer > 0)
            {
                camToShake.position = originalCamPos + Random.insideUnitSphere * ParryShakeStrength;
                shakeTimer -= Time.unscaledDeltaTime;
                yield return null;
            }
            camToShake.position = originalCamPos;

            if (vintageMaterial != null) vintageMaterial.SetFloat("_Intensity", 0f);
            TimeScaleController.Release(parryTimeScaleKey);

            if (!isSpecialAttack) StartCoroutine(FadeSpecialDimOverlay(false));
        }

        public IEnumerator TriggerBlockCinematic(bool isSpecialAttack)
        {
            if (isSpecialAttack) yield break;
            StartCoroutine(FadeSpecialDimOverlay(true));
            yield return new WaitForSeconds(0.3f);
            StartCoroutine(FadeSpecialDimOverlay(false));
        }
    }
}
