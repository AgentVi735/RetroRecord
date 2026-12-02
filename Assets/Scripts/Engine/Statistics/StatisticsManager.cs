namespace RetroRecord.Engine.Statistics
{
    public class StatisticsManager
    {
        public static StatisticsManager Instance { get; private set; }

        private Statistics m_statistics;
        public Statistics Statistics => m_statistics;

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
        }

        public void FinishSustain(ulong time)
        {
            m_statistics.SustainLength += time;
        }

        public void MissNote()
        {
            m_statistics.NotesMissed++;
        }

        public void OverrideStatistics(Statistics newStatistics) => m_statistics = newStatistics;
    }
}
