using System.Collections;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.UI.Statistics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RetroRecord.Library.UI
{
    public class UISongInfo : MonoBehaviour
    {
        [SerializeField]
        private VerticalLayoutGroup m_verticalLayoutGroup;
        
        [SerializeField]
        private TMP_Text m_songNameText;

        [SerializeField]
        private TMP_Text m_artistNameText;

        private string m_artistName;

        [SerializeField]
        private TMP_Text m_albumNameText;

        [SerializeField]
        private TMP_Text m_genreText;

        [SerializeField]
        private TMP_Text m_charterText;

        [SerializeField]
        private TMP_Text m_difficultyText;

        [SerializeField]
        private TMP_Text m_ratingText;

        [SerializeField]
        private StatisticsPanel m_statisticsPanel;

        private string m_songId;

        public void OnSelectAlbum(Album album)
        {
            m_songNameText.gameObject.SetActive(false);
            m_artistName = album.ArtistName;
            m_artistNameText.text = m_artistName;
            m_albumNameText.text = album.AlbumName;
            m_genreText.text = album.Genre;
            m_charterText.gameObject.SetActive(false);
            m_difficultyText.gameObject.SetActive(false);
            m_ratingText.gameObject.SetActive(false);

            m_statisticsPanel.gameObject.SetActive(false);
            
            gameObject.SetActive(true);
        }
        
        public void OnDeselectAlbum()
        {
            gameObject.SetActive(false);
        }

        public IEnumerator LoadSong(SongInfo info)
        {
            m_songId = info.SongId;
            m_songNameText.text = info.SongName;
            m_charterText.text = $"Charted by: {info.Charter}";
            m_difficultyText.text = $"Difficulty: {info.Difficulty.ToString()}";

            if (!string.IsNullOrEmpty(info.OverrideArtist))
                m_artistNameText.text = info.OverrideArtist;
            
            m_songNameText.gameObject.SetActive(true);
            m_charterText.gameObject.SetActive(true);
            m_difficultyText.gameObject.SetActive(true);
            m_ratingText.gameObject.SetActive(true);
            
            if (info.IsExplicit)
            {
                m_ratingText.text = "Explicit";
                m_ratingText.gameObject.SetActive(true);
            }
            else
                m_ratingText.gameObject.SetActive(false);

            m_statisticsPanel.LoadHighScore(info.SongId);

            yield return null;
            
            m_verticalLayoutGroup.spacing += 0.01f;
        }

        public IEnumerator OnHoverStop(string songId)
        {
            if (songId != m_songId) yield break;
            m_songId = "";
            m_songNameText.gameObject.SetActive(false);
            m_artistNameText.text = m_artistName;
            m_charterText.gameObject.SetActive(false);
            m_difficultyText.gameObject.SetActive(false);
            m_ratingText.gameObject.SetActive(false);

            m_statisticsPanel.gameObject.SetActive(false);

            yield return null;
            
            m_verticalLayoutGroup.spacing -= 0.1f;
        }
    }
}