namespace RetroRecord.Engine.Statistics
{
    public struct Statistics
    {
        public const float NOTE_HIT_SCORE_MULTIPLIER = 25;
        public const float PERFECT_NOTE_HIT_SCORE_MULTIPLIER = 50;
        public const float SUSTAIN_SCORE_MULTIPLIER = 0.01f;
        
        public uint TotalNotes;
        public uint NotesHit;
        public uint PerfectNotes;
        public uint NotesMissed;
        public ulong SustainLength;
        public uint Score;
        public uint PercentageNotesHit;
        public Difficulty Difficulty;
    }
}