using System;
using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [CreateAssetMenu(menuName = "Data/Note Color")]
    public class NoteColor : ScriptableObject
    {
        public ColorData Notes = new ColorData(0);

        public ColorData Sustains = new ColorData(0);
        
        [Serializable]
        public struct ColorData
        {
            public Color MainColor;

            [ColorUsage(showAlpha: true, hdr: true)]
            public Color MainEmissionColor;

            public Color MissedColor;

            [ColorUsage(showAlpha: true, hdr: true)]
            public Color MissedEmissionColor;

            public ColorData(int _ = 0)
            {
                MainColor = new Color(1, 0, 0.03137255f, 1);
                MainEmissionColor = new Color(5.99215651f, 0, 0.264422238f, 1);
                MissedColor = new Color(0.682353f, 0.6980392f, 0.7490196f, 1);
                MissedEmissionColor = new Color(0.04313726f, 0.04313726f, 0.04705882f, 1);
            }
        }
    }
}