using RetroRecord.SaveManagement;
using UnityEngine;

namespace RetroRecord.General.Audio
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager Instance;
        
        [SerializeField]
        private AudioSource m_audioSource;

        [SerializeField]
        private AudioData m_audioData;

        public void Initialize()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            
            m_audioSource.volume = SaveManager.SettingsData.SfxVolume;
        }

        private void OnDestroy()
        {
            Stop();
            Instance = null;
        }

        public static void PlayOneShot(AudioType type)
        {
            if (Instance == null)
                return;
            
            Instance.PlayOneShot_Internal(type);
        }
        
        private void PlayOneShot_Internal(AudioType type)
        {
            AudioClip clip = GetClip(type);

            if (clip == null)
                return;
            
            m_audioSource.PlayOneShot(clip);
        }

        public static void Play(AudioType type, bool shouldLoop = false)
        {
            if (Instance == null)
                return;
            
            Instance.Play_Internal(type, shouldLoop);
        }

        private void Play_Internal(AudioType type, bool shouldLoop = false)
        {
            AudioClip clip = GetClip(type);

            if (clip == null)
                return;
            
            if (m_audioSource.isPlaying)
                m_audioSource.Stop();

            m_audioSource.clip = clip;
            m_audioSource.loop = shouldLoop;
            
            m_audioSource.Play();
        }

        public static void Stop()
        {
            if (Instance == null)
                return;
            
            Instance.Stop_Internal();
        }

        private void Stop_Internal()
        {
            if (m_audioSource.isPlaying)
                m_audioSource.Stop();
        }

        private AudioClip GetClip(AudioType type)
        {
            if (m_audioData == null)
                return null;
            
            return type switch
            {
                AudioType.ButtonClick => m_audioData.ButtonClick,
                AudioType.SliderMove => m_audioData.SliderMove,
                AudioType.StoreEnter => m_audioData.StoreEnter,
                AudioType.VinylMove => m_audioData.VinylMove,
                AudioType.VinylGrab => m_audioData.VinylGrab,
                AudioType.VinylPlay => m_audioData.VinylPlay,
                AudioType.MissNote => m_audioData.MissNote,
                _ => null
            };
        }

        public static void UpdateVolume(float value)
        {
            if (Instance == null)
                return;
            
            Instance.Stop_Internal();
        }

        public void UpdateVolume_Internal(float value)
        {
            if (m_audioSource == null)
                return;

            m_audioSource.volume = value;
        }
    }
}