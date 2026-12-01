using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using UnityEngine;

namespace RetroRecord.Engine.Player.Renderer
{
    public class BeatlineObject : MonoBehaviour
    {
        private Beatline m_beatline;

        public double Time;

        [SerializeField]
        private SpriteRenderer m_leftRenderer;

        [SerializeField]
        private SpriteRenderer m_rightRenderer;

        [SerializeField]
        private Transform m_leftTrans;

        [SerializeField]
        private Transform m_rightTrans;

        [SerializeField]
        private float m_measureYScale = 0.2f;

        [SerializeField]
        private float m_strongYScale = 0.1f;

        [SerializeField]
        private float m_weakYScale = 0.05f;

        private BeatlineColor m_colors;

        [SerializeField]
        private float m_hardLanesXPos = -3.5f;

        [SerializeField]
        private float m_normalLanesXPos = -2.75f;

        [SerializeField]
        private float m_easyLanesXPos;

        public void Initialize(BeatlineColor beatlineColor)
        {
            m_colors = beatlineColor;
            
            float posXL;
            float posXR;

            switch (EngineSettings.Difficulty)
            {
                default:
                case Difficulty.Hard:
                    SetSprite(m_colors.FourLaneSprite);
                    posXL = m_hardLanesXPos;
                    posXR = -m_hardLanesXPos;
                    break;
                case Difficulty.Normal:
                    SetSprite(m_colors.ThreeLaneSprite);
                    posXL = m_normalLanesXPos;
                    posXR = -m_normalLanesXPos;
                    break;
                case Difficulty.Easy:
                    SetSprite(m_colors.FourLaneSprite);
                    posXL = m_easyLanesXPos;
                    posXR = -m_easyLanesXPos;
                    m_rightRenderer.gameObject.SetActive(false);
                    break;
            }
            Vector3 posL = new(posXL, 0, 0);
            Vector3 posR = new(posXR, 0, 0);

            m_leftTrans.localPosition = posL;
            m_rightTrans.localPosition = posR;

            gameObject.SetActive(false);
        }

        public void Load(Beatline givenBeatline)
        {
            m_beatline = givenBeatline;
            Time = m_beatline.Time;
            transform.position = new Vector3(0, SyncTrack.TimeToYPos(m_beatline.Time));
            switch (m_beatline.Type)
            {
                case BeatlineType.Measure:
                    transform.localScale = new Vector3(1, m_measureYScale, 1);
                    SetColor(m_colors.MeasureColor);
                    break;
                case BeatlineType.Strong:
                    transform.localScale = new Vector3(1, m_strongYScale, 1);
                    SetColor(m_colors.StrongColor);
                    break;
                case BeatlineType.Weak:
                    transform.localScale = new Vector3(1, m_weakYScale, 1);
                    SetColor(m_colors.WeakColor);
                    break;
                default:
                    transform.localScale = transform.localScale;
                    break;
            }

            gameObject.SetActive(true);
        }

        public void Unload()
        {
            gameObject.SetActive(false);
        }

        private void SetSprite(Sprite sprite)
        {
            m_leftRenderer.sprite = sprite;
            m_rightRenderer.sprite = sprite;
        }

        private void SetColor(Color color)
        {
            m_leftRenderer.color = color;
            m_rightRenderer.color = color;
        }
    }
}