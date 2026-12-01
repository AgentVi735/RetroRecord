using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [CreateAssetMenu(menuName = "Data/Note Color")]
    public class NoteColor : ScriptableObject
    {
        public Color m_noteColor = Color.white;

        [ColorUsage(showAlpha:true, hdr:true)]
        public Color m_noteColorEmission = Color.white;

        public Color m_missedNoteColor = Color.white;

        [ColorUsage(showAlpha:true, hdr:true)]
        public Color m_missedNoteColorEmission = Color.white;

        public Color m_lineColor = Color.white;

        public Color m_missedLineColor = Color.white;
    }
}