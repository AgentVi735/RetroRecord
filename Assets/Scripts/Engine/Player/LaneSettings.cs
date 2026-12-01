using System;
using UnityEngine;

namespace RetroRecord.Engine.Player
{
    [CreateAssetMenu(menuName = "Settings/Lane")]
    public class LaneSettings : ScriptableObject
    {
        [Serializable]
        public class LaneData
        {
            [field: SerializeField]
            public Material PrimaryMaterial { get; private set; }

            [field: SerializeField]
            public Material SecondaryMaterial { get; private set; }

            [field: SerializeField]
            public Color DefaultColor { get; private set; }

            [field: SerializeField]
            public Color SecondaryColor { get; private set; }

#if UNITY_EDITOR
            public void Reset()
            {
                DefaultColor = Color.white;
                SecondaryColor = Color.white;
            }
#endif
        }

        [field: SerializeField]
        public LaneData Lanes { get; private set; }

        [field: SerializeField]
        public LaneData Strikeline { get; private set; }

        [field: SerializeField]
        public LaneData StrikelineHit { get; private set; }

#if UNITY_EDITOR
        private void Reset()
        {
            Lanes.Reset();
            Strikeline.Reset();
            StrikelineHit.Reset();
        }
#endif
    }
}