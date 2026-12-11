namespace RetroRecord.Engine.Statistics
{
    public class StatisticsManager
    {
        public static StatisticsManager Instance { get; private set; }

        private Statistics m_statistics;
        public Statistics Statistics => m_statistics;

        private uint m_currentCombo;
        
        public StatisticsManager()
        {
            Instance = this;
            m_statistics = new Statistics();
        }

        public void Dispose()
        {
            Instance = null;
        }

        public void SetTotalNotes(uint totalNotes)
        {
            m_statistics.TotalNotes = totalNotes;
        }

        public void HitNote(bool isPerfect)
        {
            m_statistics.NotesHit++;
            if (isPerfect)
                m_statistics.PerfectNotes++;
            m_currentCombo++;
            if (m_currentCombo > m_statistics.MaxCombo)
                m_statistics.MaxCombo = m_currentCombo;
        }

        public void FinishSustain(ulong time)
        {
            m_statistics.SustainLength += time;
        }

        public void MissNote()
        {
            m_statistics.NotesMissed++;
            if (m_currentCombo > m_statistics.MaxCombo)
                m_statistics.MaxCombo = m_currentCombo;
            m_currentCombo = 0;
        }

        public void OverrideStatistics(Statistics newStatistics) => m_statistics = newStatistics;
    }
}
