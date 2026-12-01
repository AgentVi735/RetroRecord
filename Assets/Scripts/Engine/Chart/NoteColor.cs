using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [CreateAssetMenu(menuName = "Data/Note Color")]
    public class NoteColor : ScriptableObject
    {
        public Color MainColor = new(1, 0, 0.03137255f, 1);

        [ColorUsage(showAlpha: true, hdr: true)]
        public Color MainEmissionColor = new(5.99215651f, 0, 0.264422238f, 1);

        public Color MissedColor = new(0.682353f, 0.6980392f, 0.7490196f, 1);

        [ColorUsage(showAlpha: true, hdr: true)]
        public Color MissedEmissionColor = new(0.04313726f, 0.04313726f, 0.04705882f, 1);

        public Gradient LineGradient = new()
        {
            colorKeys = new[]
            {
                new GradientColorKey
                {
                    color = new Color(0.38823530077934265f, 0.07058823853731155f, 0.08235294371843338f, 1),
                    time = 0
                },
                new GradientColorKey
                {
                    color = new Color(0.35849058628082275f, 0.07271271198987961f, 0.1713741570711136f, 1),
                    time = 0.5823605706874189f
                },
                new GradientColorKey
                {
                    color = new Color(0.2651848793029785f, 0.05598077550530434f, 0.3207547068595886f, 1),
                    time = 1
                }
            }
        };
        
        public Gradient MissedLineGradient = new()
        {
            colorKeys = new[]
            {
                new GradientColorKey
                {
                    color = new Color(0.30188679695129395f, 0.3004628121852875f, 0.3004628121852875f, 1),
                    time = 0
                },
                new GradientColorKey
                {
                    color = new Color(0.1603773832321167f, 0.1490299254655838f, 0.1490299254655838f, 1),
                    time = 1
                }
            }
        };
    }
}