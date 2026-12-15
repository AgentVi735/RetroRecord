using System.Globalization;
using RetroRecord.Engine.Settings;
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
        private bool m_isInitialized;

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (m_isInitialized)
                return;

            m_isInitialized = true;
            m_musicSlider.value = m_engineSettings.Volume;
            if (m_audioDelayField != null)
                m_audioDelayField.text = m_engineSettings.AudioOffset.ToString(CultureInfo.InvariantCulture);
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
            RecordStoreManager.s_Instance.OnVolumeChange();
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

        private void SaveSettingsData()
        {
            SaveManager.SettingsData.AudioOffset = m_engineSettings.AudioOffset;
            SaveManager.SettingsData.MusicVolume = m_engineSettings.Volume;

            if (m_controlsMenu != null)
                m_controlsMenu.Save();
        }
    }
}