using System.Collections;
using RetroRecord.Engine.Player;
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
        private StatisticsPanel m_statisticsPanel;

        [SerializeField]
        private SongPanel m_songPanel;
        
        public void Enable()
        {
            m_canvasGroup.alpha = 0;
            m_statisticsPanel.LoadStatistics(StatisticsManager.Instance.Statistics);
            m_songPanel.Load(EngineSettings.Song.SongInfo);
            gameObject.SetActive(true);
            StartCoroutine(LerpFadeCoroutine(true));
        }
        
        private IEnumerator LerpFadeCoroutine(bool toggle)
        {
            float startAlpha = m_canvasGroup.alpha;
            float endAlpha = toggle ? 1 : 0;

            m_canvasGroup.interactable = false;
            m_canvasGroup.blocksRaycasts = false;

            for (float i = 0; i < m_fadeTime; i += Time.unscaledDeltaTime)
            {
                m_canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, i / m_fadeTime);
                yield return null;
            }

            m_canvasGroup.alpha = endAlpha;
            if (!toggle) yield break;
            m_canvasGroup.interactable = true;
            m_canvasGroup.blocksRaycasts = true;
        }

        public void OnContinueButton()
        {
            EngineManager.s_Instance.OnExitStatistics();
        }
    }
}