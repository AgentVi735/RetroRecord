using System.Collections;
using System.Linq;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using UnityEngine;

namespace RetroRecord.Library
{
    public class JukeboxPlayer : MonoBehaviour
    {
        [SerializeField]
        private EngineSettingsObj m_engineSettingsObj;
        
        [SerializeField]
        private AlbumLibrary m_albumLibrary;

        [SerializeField]
        private AudioSource m_audioSource;

        private Song[] m_songs;

        private int m_songIndex;

        private bool m_isPlaying;

        private float m_volume;

        [SerializeField]
        private float m_fadeTime;

        public void Initialize()
        {
            m_songs = (from album in m_albumLibrary.Albums
                where album.Songs is { Length: > 0 }
                from song in album.Songs
                where song?.SongInfo.Audio != null
                select song).ToArray();

            m_volume = m_engineSettingsObj.Volume;
            m_audioSource.volume = m_volume;
            
            ResetQueue();
        }

        public void ResetQueue()
        {
            m_songIndex = 0;
            Shuffle();
            PlaySong(m_songIndex);
        }
        
        private void Shuffle()
        {
            System.Random random = new();
            m_songs = m_songs.OrderBy(_ => random.Next()).ToArray();
        }
        
        private void PlaySong(int idx)
        {
            if (m_audioSource.isPlaying)
                m_audioSource.Stop();
            m_audioSource.clip = m_songs[idx].SongInfo.Audio;
            m_audioSource.Play();
            StartCoroutine(OnFinishSong());
        }

        private IEnumerator OnFinishSong()
        {
            m_isPlaying = true;

            bool finished = false;
            
            while (m_isPlaying)
            {
                yield return new WaitForSeconds(m_audioSource.clip.length);
                m_isPlaying = false;
                finished = true;
            }

            Debug.Log(finished);
            if (!finished)
                yield break;
            
            m_songIndex++;
            if (m_songIndex >= m_songs.Length)
            {
                m_songIndex = 0;
                Shuffle();
            }
            
            PlaySong(m_songIndex);
        }

        public void StopSong()
        {
            m_isPlaying = false;
            m_audioSource.Stop();
        }

        public void UpdateVolume()
        {
            m_volume = m_engineSettingsObj.Volume;
            m_audioSource.volume = m_volume;
        }

        public void FadeVolume(bool shouldTurnOff)
        {
            StartCoroutine(TweenVolume(shouldTurnOff));
        }
        
        private IEnumerator TweenVolume(bool shouldTurnOff)
        {
            float startVolume = m_audioSource.volume;
            float endVolume = shouldTurnOff ? 0 : m_volume;

            for (float i = 0; i < m_fadeTime; i += Time.deltaTime)
            {
                float ratio = i / m_fadeTime;
                float volume = Mathf.Lerp(startVolume, endVolume, ratio);
                
                m_audioSource.volume = volume;
                yield return null;
            }

            m_audioSource.volume = endVolume;
            
            if (shouldTurnOff)
                StopSong();
        }
    }
}