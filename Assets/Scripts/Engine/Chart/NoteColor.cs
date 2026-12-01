using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [CreateAssetMenu(menuName = "Data/Note Color")]
    public class NoteColor : ScriptableObject
    {
        public Color MainColor = Color.white;

        [ColorUsage(showAlpha:true, hdr:true)]
        public Color MainEmissionColor = Color.white;

        public Color MissedColor = Color.white;

        [ColorUsage(showAlpha:true, hdr:true)]
        public Color MissedEmissionColor = Color.white;

        public Gradient LineGradient;

        public Color MissedLineColor = Color.white;
    }
}