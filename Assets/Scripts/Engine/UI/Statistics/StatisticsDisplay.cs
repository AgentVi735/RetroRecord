using System.Collections;
using RetroRecord.Engine.Settings;
using RetroRecord.Engine.Statistics;
using TMPro;
using UnityEngine;

namespace RetroRecord.Engine.UI.Statistics
{
    public class StatisticsDisplay : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup m_canvasGroup;

        [SerializeField]
        private float m_fadeTime;

        [SerializeField]
        private TMP_Text m_scoreText;

        [SerializeField]
        private TMP_Text m_notesHitText;

        [SerializeField]
        private TMP_Text m_perfectNotesHitText;

        [SerializeField]
        private TMP_Text m_notesMissedText;
        
        public void Enable()
        {
            m_canvasGroup.alpha = 0;
            LoadStatistics(StatisticsManager.Instance.Statistics);
            gameObject.SetActive(true);
            StartCoroutine(LerpFadeCoroutine(true));
        }
        
        private IEnumerator LerpFadeCoroutine(bool toggle)
        {
            float startAlpha = m_canvasGroup.alpha;
            float endAlpha = toggle ? 1 : 0;

            m_canvasGroup.interactable = false;

            for (float i = 0; i < m_fadeTime; i += Time.unscaledDeltaTime)
            {
                m_canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, i / m_fadeTime);
                yield return null;
            }

            m_canvasGroup.alpha = endAlpha;
            if (!toggle) yield break;
            m_canvasGroup.interactable = true;
        }

        private void LoadStatistics(Engine.Statistics.Statistics statistics)
        {
            float hitPercentageFloat = (float)statistics.NotesHit / statistics.TotalNotes * 100;
            float perfectPercentageFloat = (float)statistics.PerfectNotes / statistics.NotesHit * 100;
            int hitPercentage = Mathf.FloorToInt(hitPercentageFloat);
            statistics.PercentageNotesHit = (uint)hitPercentage;
            int perfectPercentage = Mathf.FloorToInt(perfectPercentageFloat);
            if (statistics.PerfectNotes == 0)
                perfectPercentage = 0;
            if (statistics.NotesHit == 0)
                hitPercentage = 0;
            double score = 0;
            score += (statistics.NotesHit - statistics.PerfectNotes) * Engine.Statistics.Statistics.NOTE_HIT_SCORE_MULTIPLIER;
            score += statistics.PerfectNotes * Engine.Statistics.Statistics.PERFECT_NOTE_HIT_SCORE_MULTIPLIER;
            score += statistics.SustainLength * Engine.Statistics.Statistics.SUSTAIN_SCORE_MULTIPLIER;
            statistics.Score = (uint)Mathf.FloorToInt((float)score);
            m_notesHitText.text = $"{statistics.Score}";
            m_notesHitText.text = $"{statistics.NotesHit} / {statistics.TotalNotes} ({hitPercentage}%)";
            m_perfectNotesHitText.text = $"{statistics.PerfectNotes} ({perfectPercentage}%)";
            m_notesMissedText.text = $"{statistics.NotesMissed}";
            
            statistics.Difficulty = EngineSettings.Difficulty;
            StatisticsManager.Instance.OverrideStatistics(statistics);
        }
    }
}