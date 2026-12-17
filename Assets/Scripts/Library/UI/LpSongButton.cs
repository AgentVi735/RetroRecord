using RetroRecord.Engine.Chart;
using RetroRecord.General.UI;
using RetroRecord.SaveManagement;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RetroRecord.Library.UI
{
    public class LpSongButton : UIButton
    {
        [SerializeField]
        private TMP_Text m_text;

        [SerializeField]
        private TMP_Text m_scoreText;

        [SerializeField]
        private UITextColors m_textColors;
        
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
            transform.localScale = Vector3.one;
            m_song = song;

            if (m_song != null)
            {
                interactable = true;
                m_text.text = m_song.SongInfo.SongName;
                m_text.color = m_textColors.Default;
                SaveData.SaveSongData songData = SaveManager.SaveData.GetSongData(song.SongInfo.SongId);
                SaveData.SongScoreData scoreData = null;
                if (songData != null)
                {
                    int highestIdx = -1;
                    for (int i = 0; i < songData.Scores.Length; i++)
                    {
                        if (songData.Scores[i].Score != 0)
                            highestIdx = i;
                    }

                    if (highestIdx != -1)
                        scoreData = songData.Scores[highestIdx];
                }
                
                if (scoreData == null || scoreData.Score == 0)
                    m_scoreText.gameObject.SetActive(false);
                else
                {
                    m_scoreText.gameObject.SetActive(true);
                    m_scoreText.text = $"{scoreData.Difficulty} - {scoreData.PercentageNotesHit}% - {scoreData.Score}";
                }
            }
            else
            {
                interactable = false;
                m_scoreText.gameObject.SetActive(false);
                m_text.text = "???";
                m_text.color = m_textColors.Disabled;
            }
            
            gameObject.SetActive(true);
        }

        public void Load(string song)
        {
            transform.localScale = Vector3.one;
            m_song = null;

            interactable = false;
            m_scoreText.gameObject.SetActive(false);
            m_text.text = song;
            m_text.color = m_textColors.Disabled;
            
            gameObject.SetActive(true);
        }

        public void Load(Difficulty difficulty, string songId)
        {
            transform.localScale = Vector3.one;
            m_song = null;
            m_difficulty = difficulty;
            
            interactable = true;
            m_text.text = difficulty.ToString();
            m_text.color = m_textColors.Default;
            
            SaveData.SaveSongData songData = SaveManager.SaveData.GetSongData(songId);
            SaveData.SongScoreData scoreData = null;
            if (songData?.Scores[(int)difficulty] != null)
                scoreData = songData.Scores[(int)difficulty];

            if (scoreData == null || scoreData.Score == 0)
                m_scoreText.gameObject.SetActive(false);
            else
            {
                m_scoreText.gameObject.SetActive(true);
                m_scoreText.text = $"{scoreData.PercentageNotesHit}% - {scoreData.Score}";
            }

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