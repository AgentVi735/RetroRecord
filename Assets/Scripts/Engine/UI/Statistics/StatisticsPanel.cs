using RetroRecord.Engine.Settings;
using RetroRecord.Engine.Statistics;
using RetroRecord.SaveManagement;
using TMPro;
using UnityEngine;

namespace RetroRecord.Engine.UI.Statistics
{
    public class StatisticsPanel : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text m_scoreText;

        [SerializeField]
        private string m_scorePrefix;
        
        [SerializeField]
        private TMP_Text m_highScoreText;

        [SerializeField]
        private string m_highScorePrefix;

        [SerializeField]
        private TMP_Text m_totalNotesText;

        [SerializeField]
        private string m_totalNotesPrefix;
        
        [SerializeField]
        private TMP_Text m_notesHitText;

        [SerializeField]
        private string m_notesHitPrefix;

        [SerializeField]
        private TMP_Text m_perfectNotesHitText;

        [SerializeField]
        private string m_perfectNotesPrefix;

        [SerializeField]
        private TMP_Text m_notesMissedText;

        [SerializeField]
        private string m_notesMissedPrefix;

        [SerializeField]
        private TMP_Text m_maxComboText;

        [SerializeField]
        private string m_maxComboPrefix;

        [SerializeField]
        private TMP_Text m_difficultyText;

        [SerializeField]
        private string m_difficultyPrefix;

        public void LoadStatistics(Engine.Statistics.Statistics statistics)
        {
            statistics.Difficulty = EngineSettings.Difficulty;
            
            float hitPercentageFloat = (float)statistics.NotesHit / statistics.TotalNotes * 100;
            float perfectPercentageFloat = (float)statistics.PerfectNotes / statistics.NotesHit * 100;
            float missPercentageFloat = (float)statistics.NotesMissed / statistics.TotalNotes * 100;
            
            int hitPercentage = Mathf.FloorToInt(hitPercentageFloat);
            statistics.PercentageNotesHit = (uint)hitPercentage;
            int perfectPercentage = Mathf.FloorToInt(perfectPercentageFloat);
            int missedPercentage = Mathf.FloorToInt(missPercentageFloat);
            
            if (statistics.PerfectNotes == 0)
                perfectPercentage = 0;
            if (statistics.NotesHit == 0)
                hitPercentage = 0;
            if (statistics.NotesMissed == 0)
                missedPercentage = 0;
            
            double score = 0;
            score += (statistics.NotesHit - statistics.PerfectNotes) * Engine.Statistics.Statistics.NOTE_HIT_SCORE_MULTIPLIER;
            score += statistics.PerfectNotes * Engine.Statistics.Statistics.PERFECT_NOTE_HIT_SCORE_MULTIPLIER;
            score += statistics.SustainLength * Engine.Statistics.Statistics.SUSTAIN_SCORE_MULTIPLIER;
            
            statistics.Score = (uint)Mathf.FloorToInt((float)score);

            SaveData.SaveSongData songData = SaveManager.SaveData.GetSongData(EngineSettings.Song.SongInfo.SongId);
            SaveData.SongScoreData scoreData = songData.Scores[(int)statistics.Difficulty];

            uint highScore = statistics.Score;

            if (scoreData.Score > statistics.Score)
                highScore = scoreData.Score;
            
            m_scoreText.text = $"{m_scorePrefix}{statistics.Score}";
            m_highScoreText.text = $"{m_highScorePrefix}{highScore}";
            m_notesHitText.text = $"{m_notesHitPrefix}{statistics.NotesHit} ({hitPercentage}%)";
            m_perfectNotesHitText.text = $"{m_perfectNotesPrefix}{statistics.PerfectNotes} ({perfectPercentage}%)";
            m_notesMissedText.text = $"{m_notesMissedPrefix}{statistics.NotesMissed} ({missedPercentage}%)";
            m_maxComboText.text = $"{m_maxComboPrefix}{statistics.MaxCombo}";
            
            StatisticsManager.Instance.OverrideStatistics(statistics);
        }

        public void LoadHighScore(string songId)
        {
            SaveData.SaveSongData songData = SaveManager.SaveData.GetSongData(songId);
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

            if (scoreData == null)
            {
                gameObject.SetActive(false);
                return;
            }
            
            if (m_scoreText != null)
                m_scoreText.text = $"{m_scorePrefix}{scoreData.Score}";
            
            if (m_highScoreText != null)
                m_highScoreText.text = $"{m_highScorePrefix}{scoreData.Score}";
            
            if (m_notesHitText != null)
                m_notesHitText.text = $"{m_notesHitPrefix}{scoreData.PercentageNotesHit}%";
            
            if (m_difficultyText != null)
                m_difficultyText.text = $"{m_difficultyPrefix}{scoreData.Difficulty}";
            
            gameObject.SetActive(true);
        }
    }
}