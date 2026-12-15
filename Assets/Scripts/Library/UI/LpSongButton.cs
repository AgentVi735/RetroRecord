using RetroRecord.Engine.Chart;
using RetroRecord.General.UI;
using RetroRecord.SaveManagement;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RetroRecord.Library.UI
{
    public class LpSongButton : UIButton
    {
        [SerializeField]
        private TMP_Text m_text;

        [SerializeField]
        private TMP_Text m_scoreText;
        
        private Song m_song;

        private Difficulty m_difficulty;

        private UILpManager m_uiLpManager;
        
        public void Setup(UILpManager lpManager)
        {
            gameObject.SetActive(false);
            m_uiLpManager = lpManager;
        }

        public void Load(Song song)
        {
            m_song = song;

            if (m_song != null)
            {
                interactable = true;
                m_text.text = m_song.SongInfo.SongName;
                SaveData.SongScoreData data = SaveManager.SaveData.GetHighScoreData(song.SongInfo.SongId);
                if (data == null || data.Score == 0)
                    m_scoreText.gameObject.SetActive(false);
                else
                {
                    m_scoreText.gameObject.SetActive(true);
                    m_scoreText.text = $"{data.Difficulty} - {data.PercentageNotesHit}% - {data.Score}";
                }
            }
            else
            {
                interactable = false;
                m_scoreText.gameObject.SetActive(false);
                m_text.text = "???";
            }
            
            gameObject.SetActive(true);
        }

        public void Load(string song)
        {
            m_song = null;

            interactable = false;
            m_scoreText.gameObject.SetActive(false);
            m_text.text = song;
            
            gameObject.SetActive(true);
        }

        public void Load(Difficulty difficulty)
        {
            m_song = null;
            m_difficulty = difficulty;
            
            interactable = true;
            m_text.text = difficulty.ToString();
            
            m_scoreText.gameObject.SetActive(false);

            gameObject.SetActive(true);
        }

        public void Disable()
        {
            gameObject.SetActive(false);
        }

        public void OnPress()
        {
            if (m_song != null)
                m_uiLpManager.OnSelectSong(m_song);
            else
                m_uiLpManager.OnSelectDifficulty(m_difficulty);
        }
        
        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (m_song == null) return;
            m_uiLpManager.OnHoverSong(m_song.SongInfo);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            if (m_song == null) return;
            m_uiLpManager.OnHoverStop(m_song.SongInfo.SongId);
        }
    }
}