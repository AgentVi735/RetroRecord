using UnityEngine;

namespace Engine.Player.Renderer
{
    public class ParticleManager : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem m_particleSystem;

        public void ChangeColor(ParticleSystem.MinMaxGradient newGradient)
        {
            ParticleSystem.MainModule main = m_particleSystem.main;
            main.startColor = newGradient;
        }

        public void PlayParticle(bool isHolding = false)
        {
            m_particleSystem.Stop();
            ParticleSystem.MainModule main = m_particleSystem.main;
            main.loop = isHolding;
            m_particleSystem.Play();
        }
        
        public void PlayParticle(ParticleSystem.MinMaxGradient newGradient, bool isHolding = false)
        {
            ChangeColor(newGradient);
            PlayParticle(isHolding);
        }

        public void StopParticle()
        {
            ParticleSystem.MainModule main = m_particleSystem.main;
            main.loop = false;
            m_particleSystem.Stop();
        }
    }
}