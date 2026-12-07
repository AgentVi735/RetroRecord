using System;
using UnityEditor;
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
            public void Reset(int idx)
            {
                DefaultColor = Color.white;
                SecondaryColor = Color.white;

                switch (idx)
                {
                    case 0:
                        if (AssetDatabase.AssetPathExists("Assets/Models/Game/Lanes/Lane 1/Lane 1.mat"))
                        {
                            PrimaryMaterial =
                                (Material)AssetDatabase.LoadAssetAtPath("Assets/Models/Game/Lanes/Lane 1/Lane 1.mat",
                                    typeof(Material));
                        }
                        
                        if (AssetDatabase.AssetPathExists("Assets/Models/Game/Lanes/Lane 1/Lane 1.2.mat"))
                        {
                            SecondaryMaterial =
                                (Material)AssetDatabase.LoadAssetAtPath("Assets/Models/Game/Lanes/Lane 1/Lane 1.2.mat",
                                    typeof(Material));
                        }

                        break;
                    default:
                        if (AssetDatabase.AssetPathExists("Assets/Models/Game/Strikeline/Strikeline 1.mat"))
                        {
                            PrimaryMaterial =
                                (Material)AssetDatabase.LoadAssetAtPath("Assets/Models/Game/Strikeline/Strikeline 1.mat",
                                    typeof(Material));
                        }
                        
                        if (AssetDatabase.AssetPathExists("Assets/Models/Game/Strikeline/Strikeline 1.mat"))
                        {
                            SecondaryMaterial =
                                (Material)AssetDatabase.LoadAssetAtPath("Assets/Models/Game/Strikeline/Strikeline 1.mat",
                                    typeof(Material));
                        }

                        break;
                }
            }
#endif
        }

        [field: SerializeField]
        public LaneData Lanes { get; private set; }

        [field: SerializeField]
        public LaneData Strikeline { get; private set; }

        [field: SerializeField]
        public LaneData StrikelineHit { get; private set; }

        [field: SerializeField]
        public ParticleSystem.MinMaxGradient HitParticleColor { get; private set; }

        [field: SerializeField]
        public ParticleSystem.MinMaxGradient PerfectHitParticleColor { get; private set; }

#if UNITY_EDITOR
        private void Reset()
        {
            Lanes ??= new LaneData();
            Lanes.Reset(0);
            Strikeline ??= new LaneData();
            Strikeline.Reset(1);
            StrikelineHit ??= new LaneData();
            StrikelineHit.Reset(2);
            
            HitParticleColor = new ParticleSystem.MinMaxGradient
            {
                mode = ParticleSystemGradientMode.RandomColor,
                gradient = new Gradient
                {
                    mode = GradientMode.Blend,
                    colorKeys = new []
                    {
                        new GradientColorKey
                        {
                            color = new Color(1,0,0),
                            time = 0
                        },
                        new GradientColorKey
                        {
                            color = new Color(0, 0.030966520309448242f, 1),
                            time = 1
                        }
                    }
                }
            };
            
            PerfectHitParticleColor = new ParticleSystem.MinMaxGradient
            {
                mode = ParticleSystemGradientMode.RandomColor,
                gradient = new Gradient
                {
                    mode = GradientMode.Blend,
                    colorKeys = new []
                    {
                        new GradientColorKey
                        {
                            color = new Color(1,0.906f,0.627f),
                            time = 0
                        },
                        new GradientColorKey
                        {
                            color = Color.gold,
                            time = 1
                        }
                    }
                }
            };
        }
#endif
    }
}