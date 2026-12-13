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

        public void PlayParticle(bool shouldLoop = false)
        {
            m_particleSystem.Stop();
            ParticleSystem.MainModule main = m_particleSystem.main;
            main.loop = shouldLoop;
            m_particleSystem.Play();
        }
        
        public void PlayParticle(ParticleSystem.MinMaxGradient newGradient, bool shouldLoop = false)
        {
            ChangeColor(newGradient);
            PlayParticle(shouldLoop);
        }

        // public void StopParticle()
        // {
        //     ParticleSystem.MainModule main = m_particleSystem.main;
        //     main.duration = m_particleSystem.time;
        //     main.loop = false;
        //     m_particleSystem.Stop();
        // }

        public void ForceStopParticle()
        {
            ParticleSystem.MainModule main = m_particleSystem.main;
            main.loop = false;
            m_particleSystem.Stop();
        }
    }
}