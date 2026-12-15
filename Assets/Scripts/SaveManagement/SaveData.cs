using System;
using System.Collections.Generic;
using UnityEngine;

namespace RetroRecord.SaveManagement
{
    [Serializable]
    public class SaveData
    {
        public string Version;

        private Dictionary<string, SaveSongData> m_scores;
        
        public SaveSongData[] Scores = Array.Empty<SaveSongData>();

        [Serializable]
        public class SaveSongData
        {
            public string SongId;
            public SongScoreData[] Scores = { new(), new(), new() };
            public uint PlayCount;
            public uint FinishCount;
        }
        
        [Serializable]
        public class SongScoreData
        {
            public int PercentageNotesHit;
            public uint Score;
            public Difficulty Difficulty;
        }

        public void LoadScores()
        {
            m_scores = new Dictionary<string, SaveSongData>();
            foreach (SaveSongData data in Scores)
                m_scores.TryAdd(data.SongId, data);
        }

        public void SetScore(SongScoreData data, string songId)
        {
            SaveSongData saveData = GetSongData(songId) ?? new SaveSongData();
            saveData.SongId = songId;

            int idx = (int)data.Difficulty;
            saveData.Scores[idx] = data;

            SetData(songId, saveData);
        }
        
        public uint GetScore(string songId, Difficulty difficulty)
        {
            if (!m_scores.ContainsKey(songId)) return 0;
            bool validValue = m_scores.TryGetValue(songId, out SaveSongData data);
            if (validValue)
                return data.Scores[(int)difficulty].Score;

            return 0;
        }
        
        public float GetHitPercentage(string songId, Difficulty difficulty)
        {
            if (!m_scores.ContainsKey(songId)) return 0;
            bool validValue = m_scores.TryGetValue(songId, out SaveSongData data);
            return validValue ? data.Scores[(int)difficulty].PercentageNotesHit : 0;
        }

        public SaveSongData GetSongData(string songId)
        {
            if (m_scores == null)
            {
                Debug.LogWarning("Scores dictionary is null");
                m_scores = new Dictionary<string, SaveSongData>();
                return null;
            }
            if (!m_scores.ContainsKey(songId))
                return SetData(songId);
            bool validValue = m_scores.TryGetValue(songId, out SaveSongData data);
            return validValue ? data : SetData(songId);
        }

        public void UpdateScoresArray()
        {
            if (m_scores == null || m_scores.Count == 0)
            {
                Scores = Array.Empty<SaveSongData>();
                return;
            }
            Scores = new SaveSongData[m_scores.Count];
            int idx = 0;
            foreach (KeyValuePair<string, SaveSongData> valuePair in m_scores)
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

        public void AddPlayCount(string songId, bool didFinish = true)
        {
            SaveSongData saveData = GetSongData(songId) ?? new SaveSongData();
            saveData.SongId = songId;

            saveData.PlayCount++;
            if (didFinish)
                saveData.FinishCount++;

            SetData(songId, saveData);
        }

        private SaveSongData SetData(string songId, SaveSongData data = null)
        {
            data ??= new SaveSongData
            {
                SongId = songId,
                Scores = new[] { new SongScoreData(), new SongScoreData(), new SongScoreData() }
            };
            
            if (m_scores.ContainsKey(songId))
                m_scores[songId] = data;
            else
                m_scores.TryAdd(songId, data);

            return data;
        }
    }
}