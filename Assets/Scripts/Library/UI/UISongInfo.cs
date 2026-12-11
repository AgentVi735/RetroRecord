using System.Collections;
using RetroRecord.Engine.Chart;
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

        private string m_songId;

        public void OnSelectAlbum(Album album)
        {
            m_songNameText.text = "";
            m_artistNameText.text = album.ArtistName;
            m_albumNameText.text = album.AlbumName;
            m_genreText.text = album.Genre;
            m_charterText.gameObject.SetActive(false);
            m_difficultyText.gameObject.SetActive(false);
            m_ratingText.gameObject.SetActive(false);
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

            yield return null;
            
            m_verticalLayoutGroup.spacing += 0.01f;
        }

        public IEnumerator OnHoverStop(string songId)
        {
            if (songId != m_songId) yield break;
            m_songId = "";
            m_songNameText.text = "";
            m_charterText.gameObject.SetActive(false);
            m_difficultyText.gameObject.SetActive(false);
            m_ratingText.gameObject.SetActive(false);

            yield return null;
            
            m_verticalLayoutGroup.spacing -= 0.1f;
        }
    }
}