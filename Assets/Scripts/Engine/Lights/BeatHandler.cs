using System;
using RetroRecord.Engine.Player;
using UnityEngine;

namespace RetroRecord.Engine.Lights
{
    public class BeatHandler
    {
        private int m_lastCount;
        private double m_currentProgress;
        private int m_currentCount => Mathf.FloorToInt((float)m_currentProgress);

        private double m_divisor;

        private uint m_numerator;
        private readonly LightTime m_timeType;

        public event Action<LightColor> Action;

        private readonly LightColor m_color;

        public BeatHandler(LightColor color, Action<LightColor> action)
        {
            Action += action;
            m_timeType = color.Time;
            m_color = color;
            m_numerator = SyncTrack.s_CurrentTimeSignature.Numerator;
            m_divisor = m_timeType.GetNumeratorDivisor(m_numerator);
        }
        
        public void Update()
        {
            if (SyncTrack.s_CurrentTimeSignature.Numerator != m_numerator)
            {
                m_numerator = SyncTrack.s_CurrentTimeSignature.Numerator;
                m_divisor = m_timeType.GetNumeratorDivisor(m_numerator);
            }
            
            uint quarterTick = SyncTrack.TimeToTick(SongPlayer.ConvertedCurrentInputTime);
            double progress = SyncTrack.GetQuarterNotePosition(quarterTick);
            
            m_currentProgress = progress / m_divisor;
            if (m_currentCount == m_lastCount) return;
            Action?.Invoke(m_color);
            m_lastCount = m_currentCount;
        }
    }
}