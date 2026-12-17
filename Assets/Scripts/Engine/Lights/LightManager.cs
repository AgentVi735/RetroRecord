using System;
using System.Collections.Generic;
using System.Linq;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Chart.Events;
using RetroRecord.Engine.Settings;
using RetroRecord.SaveManagement;
using UnityEngine;

namespace RetroRecord.Engine.Lights
{
    public class LightManager : MonoBehaviour
    {
        [SerializeField]
        private LightController[] m_lightControllers;

        [SerializeField]
        private LightController[] m_laneLights;

        [SerializeField]
        private LightController[] m_sideLights;

        private LightColor[] m_lightData;

        private LightColor m_currentSideColor;

        private LightColor m_currentLaneColor;

        private event Action<LightColor> m_onQuarterBeatSide;
        private event Action<LightColor> m_onQuarterBeatLane;

        private BeatHandler m_sideHandler;
        private BeatHandler m_lanesHandler;

        private bool m_disableLights;

        public void Initialize()
        {
            m_lightData = EngineSettings.Song.Lights;

            UpdateSettings();
            
            foreach (LightController light in m_sideLights)
            {
                light.Setup();
                if (!light.IsEnabled) continue;
                m_onQuarterBeatSide += light.OnQuarterBeat;
            }

            List<LightController> tempLaneLights = new();
            tempLaneLights.AddRange(m_laneLights.Where(light => light.IsEnabled));
            m_laneLights = tempLaneLights.ToArray();
            
            foreach (LightController light in m_laneLights)
            {
                if (!light.IsEnabled) continue;
                light.Setup();
                m_onQuarterBeatLane += light.OnQuarterBeat;
            }
        }

        private void OnDestroy()
        {
            m_onQuarterBeatSide = null;
        }
        
        public void ManualUpdate()
        {
            if (m_disableLights)
                return;
            
            m_sideHandler?.Update();
            m_lanesHandler?.Update();
        }

        public void OnLightEvent(LightsEvent lightsEvent)
        {
            uint index = lightsEvent.Index;
            if (m_lightData.Length <= index)
            {
                Debug.LogError("Color index is higher than the amount of Light Data");
                return;
            }
            
            switch (lightsEvent.Type)
            {
                default:
                case LightType.Static:
                case LightType.Switch:
                    LightColor data = m_lightData[index];
                    switch (data.Side)
                    {
                        default:
                        case LightSide.All:
                            CreateNewSideHandler(data);
                            CreateNewLaneHandler(data);
                            break;
                        case LightSide.Side:
                            CreateNewSideHandler(data);
                            break;
                        case LightSide.Lanes:
                            CreateNewLaneHandler(data);
                            break;
                    }
                    
                    if (m_disableLights)
                        return;


                    bool shouldLerp = lightsEvent.ShouldLerp;

                    ForceUpdateLights(data, lightsEvent, shouldLerp);
                    break;
                case LightType.Flash:
                    if (m_disableLights)
                        return;

                    OnFlash(lightsEvent);
                    break;
                case LightType.Lerp:
                    if (m_disableLights)
                        return;

                    OnLerp(lightsEvent);
                    break;
            }
        }

        private void ForceUpdateLights(LightColor data, LightsEvent lightsEvent, bool shouldLerp)
        {
            if (m_currentLaneColor?.Type == data.Type && data.Side is LightSide.All or LightSide.Lanes)
            {
                foreach (LightController light in m_laneLights)
                {
                    if (shouldLerp)
                        light.ForceLerpColor(m_currentLaneColor, lightsEvent.AltLightTime);
                    else
                        light.ForceChangeColor(m_currentLaneColor);
                }
            }

            if (m_currentSideColor?.Type != data.Type || data.Side is not (LightSide.All or LightSide.Side)) return;
            {
                foreach (LightController light in m_sideLights)
                {
                    if (shouldLerp)
                        light.ForceLerpColor(m_currentSideColor, lightsEvent.AltLightTime);
                    else
                        light.ForceChangeColor(m_currentSideColor);
                }
            }
        }

        private void CreateNewSideHandler(LightColor data)
        {
            m_currentSideColor = data;
            m_sideHandler = data.Type == LightType.Switch
                ? new BeatHandler(m_currentSideColor, m_onQuarterBeatSide)
                : null;
        }

        private void CreateNewLaneHandler(LightColor data)
        {
            m_currentLaneColor = data;
            m_lanesHandler = data.Type == LightType.Switch
                ? new BeatHandler(m_currentLaneColor, m_onQuarterBeatLane)
                : null;
        }

        private void OnFlash(LightsEvent lightsEvent)
        {
            LightColor color = m_lightData[lightsEvent.Index];

            if (color.Side is LightSide.All or LightSide.Lanes)
            {
                if (lightsEvent.NoteGroup != null)
                {
                    byte[] lanes = new byte[lightsEvent.NoteGroup.Notes.Length];
                    for (int i = 0; i < lightsEvent.NoteGroup.Notes.Length; i++)
                    {
                        Note note = lightsEvent.NoteGroup.Notes[i];
                        lanes[i] = note.Lane;
                    }

                    foreach (LightController light in m_laneLights)
                    {
                        if (!light.IsEnabled) continue;
                        bool shouldBeOn = lanes.Contains((byte)light.LaneIndex);
                        light.EnableLerp(lightsEvent.AltLightTime, color, shouldBeOn);
                    }
                }
            }
            
            if (color.Side is not (LightSide.All or LightSide.Side)) return;
            
            foreach (LightController light in m_sideLights)
            {
                if (!light.IsEnabled) continue;
                light.EnableLerp(lightsEvent.AltLightTime, color, true);
            }
        }

        private void OnLerp(LightsEvent lightsEvent)
        {
            LightColor color = m_lightData[lightsEvent.Index];

            if (color.Side != LightSide.Side)
            {
                foreach (LightController light in m_laneLights)
                {
                    if (!light.IsEnabled) continue;
                    light.EnableLerp(lightsEvent.AltLightTime, color, true);
                }
            }

            if (color.Side == LightSide.Lanes) return;

            foreach (LightController light in m_sideLights)
            {
                if (!light.IsEnabled) continue;
                light.EnableLerp(lightsEvent.AltLightTime, color, true);
            }
        }

        public LightSide GetLightSide(LightsEvent lightsEvent) => m_lightData[lightsEvent.Index].Side;

        public void UpdateSettings()
        {
            m_disableLights = SaveManager.SettingsData.DisableEffects;
        }
    }
}