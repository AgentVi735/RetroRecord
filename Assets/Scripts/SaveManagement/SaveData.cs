using System;
using System.Collections.Generic;
using UnityEngine;

namespace RetroRecord.SaveManagement
{
    [Serializable]
    public class SaveData
    {
        public string Version;

        private Dictionary<string, SongScoreData> m_scores;
        
        public SongScoreData[] Scores = Array.Empty<SongScoreData>();
        
        [Serializable]
        public class SongScoreData
        {
            public string SongId;
            public int PercentageNotesHit;
            public uint Score;
            public Difficulty Difficulty;
        }

        public void LoadScores()
        {
            m_scores = new Dictionary<string, SongScoreData>();
            foreach (SongScoreData data in Scores)
                m_scores.TryAdd(data.SongId, data);
        }

        public void SetScore(SongScoreData data)
        {
            if (m_scores.ContainsKey(data.SongId))
                m_scores[data.SongId] = data;
            else
                m_scores.TryAdd(data.SongId, data);
        }
        
        public uint GetScore(string songId)
        {
            if (!m_scores.ContainsKey(songId)) return 0;
            bool validValue = m_scores.TryGetValue(songId, out SongScoreData data);
            if (validValue)
                return data.Score;

            return 0;
        }
        
        public float GetHitPercentage(string songId)
        {
            if (!m_scores.ContainsKey(songId)) return 0;
            bool validValue = m_scores.TryGetValue(songId, out SongScoreData data);
            return validValue ? data.PercentageNotesHit : 0;
        }
        
        public SongScoreData GetHighScoreData(string songId)
        {
            if (m_scores == null)
            {
                Debug.LogWarning("Scores dictionary is null");
                m_scores = new Dictionary<string, SongScoreData>();
                return null;
            }
            if (!m_scores.ContainsKey(songId)) return null;
            bool validValue = m_scores.TryGetValue(songId, out SongScoreData data);
            return validValue ? data : null;
        }

        public void UpdateScoresArray()
        {
            if (m_scores == null || m_scores.Count == 0)
            {
                Scores = Array.Empty<SongScoreData>();
                return;
            }
            Scores = new SongScoreData[m_scores.Count];
            int idx = 0;
            foreach (KeyValuePair<string, SongScoreData> valuePair in m_scores)
            {
                Scores[idx] = valuePair.Value;
                idx++;
            }
        }

        public void ResetAllSongScores()
        {
            if (m_scores is { Count: > 0 })
                m_scores.Clear();
            
            UpdateScoresArray();
        }
    }
}