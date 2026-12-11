namespace RetroRecord.Engine.Statistics
{
    public struct Statistics
    {
        public const float NOTE_HIT_SCORE_MULTIPLIER = 20;
        public const float PERFECT_NOTE_HIT_SCORE_MULTIPLIER = 35;
        public const float SUSTAIN_SCORE_MULTIPLIER = 0.1f;
        
        public uint TotalNotes;
        public uint NotesHit;
        public uint PerfectNotes;
        public uint NotesMissed;
        public ulong SustainLength;
        public uint Score;
        public uint PercentageNotesHit;
        public uint MaxCombo;
        public Difficulty Difficulty;
    }
}