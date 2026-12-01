#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [CreateAssetMenu(menuName = "Data/Beatline Color")]
    public class BeatlineColor : ScriptableObject
    {
        public Sprite FourLaneSprite;

        public Sprite ThreeLaneSprite;

        public Color MeasureColor = new(1,1,1,1);

        public Color StrongColor = new(0.6509804f, 0.6509804f, 0.6509804f, 1);

        public Color WeakColor = new(0.4156863f, 0.4156863f, 0.4156863f, 1);

#if UNITY_EDITOR
        private void Reset()
        {
            if (AssetDatabase.AssetPathExists("Assets/Models/Game/Beatlines/Beatline4Lanes.png"))
            {
                FourLaneSprite =
                    (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Models/Game/Beatlines/Beatline4Lanes.png",
                        typeof(Sprite));
            }

            if (AssetDatabase.AssetPathExists("Assets/Models/Game/Beatlines/Beatline3Lanes.png"))
            {
                ThreeLaneSprite =
                    (Sprite)AssetDatabase.LoadAssetAtPath("Assets/Models/Game/Beatlines/Beatline3Lanes.png",
                        typeof(Sprite));
            }
        }
#endif
    }
}