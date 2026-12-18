using System;
using System.Collections;
using System.Linq;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace RetroRecord.Library.UI
{
    public class UILpManager : MonoBehaviour
    {
        [SerializeField]
        private RecordStoreManager m_recordStoreManager;

        [SerializeField]
        private UISongInfo m_songInfo;

        [SerializeField]
        private RectTransform m_rect;
        
        [SerializeField]
        private Transform m_buttonParent;
        
        [SerializeField]
        private LpSongButton m_buttonPrefab;
        
        private LpSongButton[] m_songButtons;

        [SerializeField]
        private EngineSettingsObj m_engineSettings;

        public void Setup(AlbumLibrary library)
        {
            int highestSongCount = (from album in library.Albums where album.Songs != null select album.Songs.Length).Prepend(0).Max();

            int highestSongNameCount = (from album in library.Albums where album.SongNames != null select album.SongNames.Length).Prepend(0).Max();

            if (highestSongNameCount > highestSongCount)
                highestSongCount = highestSongNameCount;

            if (highestSongCount < 3)
                highestSongCount = 3;
            
            m_songButtons = new LpSongButton[highestSongCount];

            for (int i = 0; i < m_songButtons.Length; i++)
            {
                LpSongButton button = Instantiate(m_buttonPrefab, m_buttonParent);
                button.Setup(this);
                m_songButtons[i] = button;
            }

            gameObject.SetActive(false);
        }

        public bool SelectAlbum(Album album)
        {
            if (!IsValidAlbum(album))
            {
                foreach (LpSongButton button in m_songButtons)
                    button.Disable();
                gameObject.SetActive(false);
                return false;
            }
            
            for (int i = 0; i < m_songButtons.Length; i++)
            {
                if (album.Songs?.Length <= i && album.SongNames?.Length <= i)
                    break;
                LpSongButton button = m_songButtons[i];
                if (album.Songs != null)
                {
                    if (album.Songs.Length > i)
                    {
                        Song song = album.Songs[i];
                        if (song != null)
                        {
                            button.Load(song);
                            continue;
                        }
                    }
                }

                if (album.SongNames == null) continue;
                {
                    if (album.SongNames.Length <= i) continue;
                    {
                        string song = album.SongNames[i];
                        if (song != null)
                            button.Load(song);
                    }
                }
            }

            m_songInfo.OnSelectAlbum(album);
            
            gameObject.SetActive(true);

            StartCoroutine(UpdateLayout());

            return true;
        }

        private IEnumerator UpdateLayout()
        {
            yield return null;
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(m_rect);
        }
        
        public void DeselectAlbum()
        {
            m_songInfo.OnDeselectAlbum();
            gameObject.SetActive(false);
            foreach (LpSongButton button in m_songButtons)
                button.Disable();
        }

        public void OnSelectSong(Song song)
        {
            foreach (LpSongButton button in m_songButtons)
                button.Disable();
            m_engineSettings.Song = song;

            if (song.Charts == null || song.Charts.Length == 0)
            {
                DeselectAlbum();
                return;
            }

            for (int i = 0; i < song.Charts.Length; i++)
                m_songButtons[i].Load(song.Charts[i].Difficulty, song.SongInfo.SongId);
            
            StartCoroutine(UpdateLayout());
        }

        public void OnHoverSong(SongInfo songInfo)
        {
            StartCoroutine(m_songInfo.LoadSong(songInfo));
        }

        public void OnHoverStop(string songId)
        {
            StartCoroutine(m_songInfo.OnHoverStop(songId));
        }
        
        public void OnSelectDifficulty(Difficulty difficulty)
        {
            m_songInfo.OnDeselectAlbum();
            gameObject.SetActive(false);
            m_engineSettings.Difficulty = difficulty;
            m_recordStoreManager.OnSelectSong();
        }

        private static bool IsValidAlbum(Album album)
        {
            bool value = album.Songs is { Length: > 0 } || album.SongNames is { Length: > 0 };
            return value;
        }
    }
}