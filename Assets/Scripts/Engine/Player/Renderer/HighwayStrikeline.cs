using Engine.Player.Renderer;
using UnityEngine;

namespace RetroRecord.Engine.Player
{
    public class HighwayStrikeline : MonoBehaviour
    {
        [SerializeField]
        private MeshRenderer m_meshRenderer;

        [SerializeField]
        private ParticleManager m_hitParticleManager;

        private LaneSettings m_settings;

        private Color m_prevColor;
        private Color m_prevColorHit;
        private Color m_newColor;
        private Color m_newColorHit;

        private int m_prevColorIdx = -1;
        private int m_colorIdx = -1;
        private bool m_isHolding;

        public void Initialize(bool isSecondary)
        {
            m_meshRenderer.material =
                isSecondary ? m_settings.Strikeline.SecondaryMaterial : m_settings.Strikeline.PrimaryMaterial;
        }

        public void UpdateSettings(LaneSettings settings) => m_settings = settings;
        
        public void ChangeColor(bool isSecondColor)
        {
            m_prevColorIdx = m_colorIdx;

            m_colorIdx = isSecondColor ? 1 : 0;

            m_prevColor = m_newColor;
            m_prevColorHit = m_newColorHit;

            UpdateColorIdx();
        }

        private void UpdateColorIdx()
        {
            if (m_colorIdx == m_prevColorIdx)
                return;

            Color color;
            Color colorHit;
            switch (m_colorIdx)
            {
                default:
                    color = m_settings.Strikeline.DefaultColor;
                    colorHit = m_settings.StrikelineHit.DefaultColor;
                    break;
                case 1:
                    color = m_settings.Strikeline.SecondaryColor;
                    colorHit = m_settings.StrikelineHit.SecondaryColor;
                    break;
            }

            m_newColor = color;
            m_newColorHit = colorHit;
        }

        public void UpdateColorAmt(float amt)
        {
            if (m_colorIdx == m_prevColorIdx)
                return;
            Color color = m_isHolding
                ? Color.Lerp(m_prevColorHit, m_newColorHit, amt)
                : Color.Lerp(m_prevColor, m_newColor, amt);
            m_meshRenderer.material.color = color;
        }

        public void Hold(bool toggle)
        {
            m_isHolding = toggle;
            m_meshRenderer.material.color = m_isHolding ? m_newColorHit : m_newColor;
        }

        public void Hit(bool isSustain, ParticleSystem.MinMaxGradient newGradient)
        {
            m_hitParticleManager.PlayParticle(newGradient, isSustain);
        }

        public void ReleaseSustain()
        {
            m_hitParticleManager.ForceStopParticle();
        }
    }
}