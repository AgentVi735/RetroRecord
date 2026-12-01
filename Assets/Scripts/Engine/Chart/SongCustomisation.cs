using RetroRecord.Engine.Player;
using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [System.Serializable]
    public class SongCustomisation
    {
        [SerializeField]
        public LaneSettings[] OverrideLanes;

        [SerializeField]
        public NoteColor OverrideNoteColors;

        [SerializeField]
        public BeatlineColor OverrideBeatlineColors;
    }
}