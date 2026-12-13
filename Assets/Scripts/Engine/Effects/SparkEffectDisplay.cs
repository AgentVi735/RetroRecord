using System.Collections;
using Engine.Player.Renderer;
using UnityEngine;

namespace RetroRecord.Engine.Effects
{
    public class SparkEffectDisplay : MonoBehaviour
    {
        private Coroutine m_showCoroutine;

        [SerializeField]
        private ParticleManager[] m_sparkManagers;
        
        public void Enable(double duration)
        {
            if (m_showCoroutine != null)
                StopCoroutine(m_showCoroutine);
            m_showCoroutine = StartCoroutine(Enable_Internal(duration));
        }

        private IEnumerator Enable_Internal(double duration)
        {
            StartSparks();
            
            yield return new WaitForSeconds((float)duration);

            StopSparks();
        }

        private void StartSparks()
        {
            foreach (var manager in m_sparkManagers)
                manager.PlayParticle(true);
        }

        private void StopSparks()
        {
            foreach (var manager in m_sparkManagers)
                manager.ForceStopParticle();
        }
    }
}