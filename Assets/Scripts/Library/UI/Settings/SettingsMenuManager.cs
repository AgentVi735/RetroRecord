using System.Globalization;
using RetroRecord.Engine.Settings;
using RetroRecord.General.Audio;
using RetroRecord.General.UI;
using RetroRecord.Library.UI.Settings.Controls;
using RetroRecord.SaveManagement;
using TMPro;
using UnityEngine;

namespace RetroRecord.Library.UI.Settings
{
    public class SettingsMenuManager : Menu
    {
        [SerializeField]
        private EngineSettingsObj m_engineSettings;
        
        [SerializeField]
        public Menu m_menuToReturnTo;

        [SerializeField]
        private ControlsMenu m_controlsMenu;

        [SerializeField]
        private UIButton m_returnButton;

        [SerializeField]
        private UIButton m_controlsButton;

        [SerializeField]
        private UISlider m_musicSlider;

        [SerializeField]
        private UISlider m_sfxSlider;
        
        [SerializeField]
        private TMP_InputField m_audioDelayField;

        [SerializeField]
        private UIToggle m_disableEffectsToggle;

        [SerializeField]
        private UIToggle m_disableBloomToggle;

        [SerializeField]
        private UIToggle m_showFpsToggle;

        [SerializeField]
        private TMP_InputField m_fpsLimitField;
        
        private bool m_isInitialized;

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (m_isInitialized)
                return;

            m_isInitialized = true;
            if (m_musicSlider != null)
                m_musicSlider.value = SaveManager.SettingsData.MusicVolume;
            if (m_sfxSlider != null)
                m_sfxSlider.value = SaveManager.SettingsData.SfxVolume;
            if (m_audioDelayField != null)
                m_audioDelayField.text = SaveManager.SettingsData.AudioOffset.ToString(CultureInfo.InvariantCulture);
            if (m_disableEffectsToggle != null)
                m_disableEffectsToggle.isOn = SaveManager.SettingsData.DisableEffects;
            if (m_disableBloomToggle != null)
                m_disableBloomToggle.isOn = SaveManager.SettingsData.DisableBloom;
            if (m_showFpsToggle != null)
                m_showFpsToggle.isOn = SaveManager.SettingsData.ShowFps;
            if (m_fpsLimitField != null)
            {
                m_fpsLimitField.text = SaveManager.SettingsData.FpsLimit <= 0
                    ? ""
                    : SaveManager.SettingsData.FpsLimit.ToString(CultureInfo.InvariantCulture);
            }
        }
        
        public void Load()
        {
            m_engineSettings.AudioOffset = SaveManager.SettingsData.AudioOffset;
            m_engineSettings.Volume = SaveManager.SettingsData.MusicVolume;
            
            if (m_controlsMenu != null)
                m_controlsMenu.Load();
            
            Initialize();
        }
        
        public void OnReturnButton()
        {
            Toggle(false);
            SaveSettingsData();
            m_menuToReturnTo.Toggle(true);
        }

        public void SetMusicVolume(float value)
        {
            m_engineSettings.Volume = value;
            RecordStoreManager.s_Instance.OnMusicVolumeChange();
        }

        public void SetSfxVolume(float value)
        {
            AudioManager.UpdateVolume(value);
        }

        public void SetAudioDelay(string value)
        {
            bool couldParse = float.TryParse(value, out float newValue);
            if (!couldParse)
                return;
            m_engineSettings.AudioOffset = newValue;
        }

        public void OnControlsButton()
        {
            Toggle(false);
            m_controlsMenu.Toggle(true);
        }

        public void OnShowFpsToggle(bool value)
        {
            SaveManager.SettingsData.ShowFps = value;
            RecordStoreManager.s_Instance.OnSettingsUpdate();
        }

        public void SetFpsLimit(string value)
        {
            bool couldParse = int.TryParse(m_fpsLimitField.text, out int newValue);
            if (couldParse)
            {
                if (newValue <= 0)
                {
                    m_fpsLimitField.text = "";
                    newValue = 0;
                }

                SaveManager.SettingsData.FpsLimit = newValue;
            }
            
            RecordStoreManager.s_Instance.OnSettingsUpdate();
        }
        
        private void SaveSettingsData()
        {
            if (m_musicSlider != null)
                SaveManager.SettingsData.MusicVolume = m_musicSlider.value;
            if (m_sfxSlider != null)
                SaveManager.SettingsData.SfxVolume = m_sfxSlider.value;
            if (m_audioDelayField != null)
                SaveManager.SettingsData.AudioOffset = m_engineSettings.AudioOffset;
            if (m_disableEffectsToggle != null)
                SaveManager.SettingsData.DisableEffects = m_disableEffectsToggle.isOn;
            if (m_disableBloomToggle != null)
                SaveManager.SettingsData.DisableBloom = m_disableBloomToggle.isOn;

            if (m_controlsMenu != null)
                m_controlsMenu.Save();
        }
    }
}