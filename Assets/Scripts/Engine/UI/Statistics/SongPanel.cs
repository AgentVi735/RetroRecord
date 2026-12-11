using RetroRecord.Engine.Chart;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RetroRecord.Engine.UI.Statistics
{
    public class SongPanel : MonoBehaviour
    {
        [SerializeField]
        private Image m_albumCoverImage;
        
        [SerializeField]
        private Image m_backgroundImage;
        
        [SerializeField]
        private TMP_Text m_songText;

        [SerializeField]
        private TMP_Text m_albumText;

        [SerializeField]
        private TMP_Text m_artistText;

        [SerializeField]
        private TMP_Text m_charterText;

        [SerializeField]
        private string m_charterPrefix;

        public void Load(SongInfo info)
        {
            m_albumCoverImage.sprite = info.Album.Cover;
            m_backgroundImage.sprite = info.Album.Cover;
            m_songText.text = info.SongName;
            m_albumText.text = info.Album.AlbumName;
            m_artistText.text = string.IsNullOrEmpty(info.OverrideArtist) ? info.Album.ArtistName : info.OverrideArtist;
            m_charterText.text = $"{m_charterPrefix}{info.Charter}";
        }
    }
}