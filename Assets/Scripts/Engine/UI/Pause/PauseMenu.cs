using RetroRecord.Engine.Player;
using RetroRecord.Engine.Settings;
using RetroRecord.General.UI;
using RetroRecord.Library.UI;
using UnityEngine;

namespace RetroRecord.Engine.UI
{
    public class PauseMenu : Menu
    {
        [SerializeField]
        private GameObject m_canvas;
        
        [SerializeField]
        private SongInfoDisplay m_infoDisplay;

        private bool m_isInfoInitialized;
        
        [SerializeField]
        private Menu m_settingsMenu;

        [SerializeField]
        private UIButton m_continueButton;

        [SerializeField]
        private UIButton m_settingsButton;

        [SerializeField]
        private UIButton m_quitButton;
        
        public override void Toggle(bool toggle)
        {
            base.Toggle(toggle);
            if (!toggle || m_isInfoInitialized) return;

            m_infoDisplay.Load(EngineSettings.Song.SongInfo);
            m_isInfoInitialized = true;
        }

        public void ToggleCanvas(bool toggle)
        {
            Toggle(toggle);
            m_canvas.SetActive(toggle);
        }
        
        public void OnContinueButton()
        {
            EngineManager.s_Instance.TogglePauseMenu(false);
        }

        public void OnSettingsButton()
        {
            Toggle(false);
            m_settingsMenu.Toggle(true);
        }

        public void OnQuitButton()
        {
            EngineManager.s_Instance.OnExitStatistics();
        }
    }
}