using System;
using System.Collections;
using RetroRecord.Engine.Lights;
using RetroRecord.Engine.Settings;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RetroRecord.Engine.Player.Renderer
{
    public class HighwayLane : MonoBehaviour
    {
        [SerializeField]
        private MeshRenderer m_meshRenderer;

        [SerializeField]
        private LightController m_lightController;

        [SerializeField]
        private HighwayStrikeline m_strikeline;

        [SerializeField]
        private Vector3 m_defaultLanePos;

        [SerializeField]
        private Vector3 m_middleLanePos;

        private Color m_prevColor;
        private Color m_newColor;
        private Coroutine m_changeColorCoroutine;

        public int Idx;
        private bool m_isEnabled;

        private InputAction m_holdInputAction;
        private InputAction m_holdInputActionAlt;
        private Action<InputAction.CallbackContext> m_holdAction;
        private Action<InputAction.CallbackContext> m_releaseAction;

        private LaneSettings m_settings;

        public void Initialize(bool shouldTurnOn, LaneSettings settings)
        {
            m_isEnabled = shouldTurnOn;
            if (!shouldTurnOn)
                gameObject.SetActive(false);
            
            m_settings = settings;
            bool isSecondary = Idx % 2 == 0;
            m_strikeline.UpdateSettings(m_settings);
            m_strikeline.Initialize(isSecondary);
            
            m_holdAction = _ => { m_strikeline.Hold(true); };
            m_releaseAction = _ => { m_strikeline.Hold(false); };

            if (!isSecondary)
            {
                m_meshRenderer.material = m_settings.Lanes.PrimaryMaterial;
                m_meshRenderer.material.color = m_settings.Lanes.DefaultColor;
                m_strikeline.ChangeColor(false);
            }
            else
            {
                m_meshRenderer.material = m_settings.Lanes.SecondaryMaterial;
                m_meshRenderer.material.color = m_settings.Lanes.SecondaryColor;
                m_strikeline.ChangeColor(true);
            }

            m_newColor = m_meshRenderer.material.color;

            m_strikeline.UpdateColorAmt(1);

            transform.localPosition = EngineSettings.CurrentDifficultySettings.AreLanesInMiddle
                ? m_middleLanePos
                : m_defaultLanePos;

            m_lightController.Setup(transform.position.x, shouldTurnOn);
        }

        public void ManualUpdate()
        {
            m_meshRenderer.material.mainTextureOffset =
                new Vector2(0, (float)SongPlayer.ConvertedCurrentInputTime * (EngineSettings.HighwaySpeed / 10));
        }

        public void ChangeColor(LaneSettings newSettings)
        {
            if (!m_isEnabled)
                return;
            if (newSettings.name == m_settings.name)
                return;
            m_settings = newSettings;
            m_strikeline.UpdateSettings(m_settings);
            Color tempNewColor;
            bool isAlt;
            if (Idx % 2 == 0)
            {
                tempNewColor = m_settings.Lanes.DefaultColor;
                isAlt = false;
            }
            else
            {
                tempNewColor = m_settings.Lanes.SecondaryColor;
                isAlt = true;
            }

            if (m_changeColorCoroutine != null)
                StopCoroutine(m_changeColorCoroutine);

            m_prevColor = m_newColor;
            m_strikeline.ChangeColor(isAlt);

            m_newColor = tempNewColor;

            m_changeColorCoroutine = StartCoroutine(ChangeColorLoop());
        }

        private IEnumerator ChangeColorLoop()
        {
            float startTime = (float)SongPlayer.CurrentAudioTime;
            float time = startTime + 60 * EngineSettings.LaneColorUpdateBeatCount / NotesManager.s_CurrentTempo;
            float amt = 0;
            while (amt < 1)
            {
                amt = Mathf.InverseLerp(startTime, time, (float)SongPlayer.CurrentAudioTime);
                m_meshRenderer.material.color = Color.Lerp(m_prevColor, m_newColor, amt);
                m_strikeline.UpdateColorAmt(amt);
                yield return null;
            }
        }

        public void SetActionEvents(InputAction action)
        {
            if (!m_isEnabled)
                return;
            if (m_holdInputAction == null)
                m_holdInputAction = action;
            else if (m_holdInputActionAlt == null)
                m_holdInputActionAlt = action;
            else
                return;
            action.started += m_holdAction;
            action.canceled += m_releaseAction;
        }

        private void OnDestroy()
        {
            if (m_holdInputAction != null)
            {
                m_holdInputAction.started -= m_holdAction;
                m_holdInputAction.canceled -= m_releaseAction;
            }

            if (m_holdInputActionAlt == null) return;
            m_holdInputActionAlt.started -= m_holdAction;
            m_holdInputActionAlt.canceled -= m_releaseAction;
        }

        public void OnNoteHit(bool isPerfect, bool isSustain)
        {
            ParticleSystem.MinMaxGradient gradient =
                isPerfect ? m_settings.PerfectHitParticleColor : m_settings.HitParticleColor;
            
            m_strikeline.Hit(isSustain, gradient);
        }

        public void OnSustainRelease()
        {
            m_strikeline.ReleaseSustain();
        }
    }
}