using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [CreateAssetMenu(menuName = "Data/Beatline Color")]
    public class BeatlineColor : ScriptableObject
    {
        public Sprite FourLaneSprite;

        public Sprite ThreeLaneSprite;

        public Color MeasureColor = Color.white;

        public Color StrongColor = Color.white;

        public Color WeakColor = Color.white;
    }
}