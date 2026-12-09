using UnityEngine;

using RPGTest.Architecture;

namespace RPGTest.Core.Managers 
{
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        public AudioSource bgmSource;
        public AudioSource sfxSource;

        private void Awake()
        {
            if (!ServiceLocator.Current.Register<AudioManager>(this))
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            ServiceLocator.Current.Unregister<AudioManager>(this);
        }

        public void PlayBGM(AudioClip clip)
        {
            if (clip == null) return;

            if (bgmSource.clip == clip) return;

            bgmSource.clip = clip;
            bgmSource.Play();
        }

        public static void TryPlaySFX(AudioClip clip)
        {
            if (clip != null && ServiceLocator.Current.TryGet(out AudioManager audio))
            {
                audio.PlaySFX(clip);
            }
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }
    }
}