using System;
using TMPro;
using UnityEngine;

namespace RetroRecord.General.UI
{
    public class FpsDisplay : MonoBehaviour, IToggleable
    {
        [SerializeField]
        private TMP_Text m_fpsText;
        
        [SerializeField]
        private float m_smoothSpeed = 1f;

        private float m_fps;
        private float m_smoothFps;

        [SerializeField]
        private bool m_doSmoothFps;

        public void Toggle(bool toggle)
        {
            gameObject.SetActive(toggle);
        }

        private void OnEnable()
        {
            m_fps = 1 / Time.unscaledDeltaTime;
            m_fpsText.text = $"{(int)m_fps} FPS";
        }

        private void Update()
        {
            m_fps = 1 / Time.unscaledDeltaTime;
            if (m_doSmoothFps)
            {
                if (Time.timeSinceLevelLoad < 0.1f) m_smoothFps = m_fps;
                m_smoothFps += (m_fps - m_smoothFps) * Mathf.Clamp(Time.unscaledDeltaTime * m_smoothSpeed, 0, 1);
                m_fpsText.text = $"{(int)m_smoothFps} FPS";
            }
            else
                m_fpsText.text = $"{(int)m_fps} FPS";
        }
    }
}