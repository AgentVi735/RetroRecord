using System.Collections;
using RetroRecord.Audio;
using RetroRecord.Engine.Effects;
using RetroRecord.Engine.Lights;
using RetroRecord.Engine.Player.Renderer;
using RetroRecord.Engine.Settings;
using RetroRecord.Engine.Statistics;
using RetroRecord.Engine.UI;
using RetroRecord.Engine.UI.Statistics;
using RetroRecord.Library;
using RetroRecord.SaveManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RetroRecord.Engine.Player
{
    public class EngineManager : MonoBehaviour
    {
        public static EngineManager s_Instance;

        [SerializeField]
        private RecordStoreManager m_recordStoreManager;

        [SerializeField]
        private VolumeProfile m_volumeProfile;
        
        [SerializeField]
        private RenderTexture m_renderTexture;

        [SerializeField]
        private GameObject m_gameParent;

        [SerializeField]
        private StatisticsDisplay m_statisticsDisplay;

        private EngineSettings EngineSettings;
        
        [SerializeField]
        private EngineSettingsObj m_engineSettingsObj;

        private BassManager BassManager;

        public BassAudioPlayer BassAudioPlayer { get; private set; }
        
        public NotesManager NotesManager { get; private set; }

        public InputManager InputManager { get; private set; }
        
        [SerializeField]
        private InputSettings m_inputSettings;

        public HighwayRenderer HighwayRenderer;

        private SongPlayer SongPlayer;

        public LightManager LightManager;

        public EffectsManager EffectsManager;

        private StatisticsManager StatisticsManager;

        [SerializeField]
        public SongInfoDisplay SongInfoDisplay;

        [SerializeField]
        private SongDurationDisplay m_songDurationDisplay;

        [SerializeField]
        private PauseMenu m_pauseMenu;

        [SerializeField]
        private bool m_autoStart;

        [SerializeField]
        private float m_delayUntilStart;

        private bool m_isPaused;

        private void Awake() => Initialize();

        private void Initialize()
        {
            s_Instance = this;
            
            m_recordStoreManager = FindAnyObjectByType<RecordStoreManager>();
            EngineSettings = new EngineSettings(m_engineSettingsObj);
            BassManager = new BassManager();
            BassAudioPlayer = new BassAudioPlayer();
            SongPlayer = new SongPlayer(this);
            HighwayRenderer.InitializeLanes();
            LightManager.Initialize();
            StatisticsManager = new StatisticsManager();
            InputManager = new InputManager(this, m_inputSettings);
            NotesManager = new NotesManager(this);
            HighwayRenderer.InitializeNotes(this);
            
            UpdateSettings();
        }

        private void OnDestroy()
        {
            InputManager?.Dispose();
            EngineSettings?.Dispose();
            BassManager?.Dispose();
            NotesManager?.Dispose();
            SongPlayer?.Dispose();
            StatisticsManager?.Dispose();
        }

        private void Start()
        {
            if (m_autoStart)
                StartCoroutine(StartSong());
        }

        private void Update()
        {
            if (!SongPlayer.Instance.HasStarted)
                return;

            if (m_isPaused)
                return;
            
            SongPlayer.ManualUpdate();
            NotesManager.ManualUpdate();
            HighwayRenderer.ManualUpdate();
            LightManager.ManualUpdate();
            InputManager.ManualUpdate();
        }

        private IEnumerator StartSong()
        {
            yield return new WaitForSeconds(m_delayUntilStart);
            m_songDurationDisplay.IsEnabled = true;
            SongPlayer.StartMusic();
        }

        public void Finished()
        {
            StartCoroutine(FinishWait());
        }

        private IEnumerator FinishWait()
        {
            yield return new WaitForSeconds(EngineSettings.TimeAfterSong);
            
            BassAudioPlayer.Dispose();
            
            m_statisticsDisplay.Enable();
            SaveManager.SaveSong(EngineSettings.Song.SongInfo.SongId, StatisticsManager.Instance.Statistics);
            StatisticsManager.Dispose();
            StatisticsManager = null;
        }

        public void OnExitStatistics()
        {
            Time.timeScale = 1;
            SaveManager.SaveData.AddPlayCount(EngineSettings.Song.SongInfo.SongId, SongPlayer.HasFinished);
            m_recordStoreManager.OnEndSong();
        }

        public void TogglePauseMenu(bool toggle)
        {
            m_isPaused = toggle;
            if (toggle)
                BassAudioPlayer.Pause();
            else
            {
                UpdateSettings();
                BassAudioPlayer.SetVolume(EngineSettings.Volume);
                SongPlayer.UpdateOffsets();
                BassAudioPlayer.Continue();
            }
            InputManager.Toggle(!toggle);
            m_pauseMenu.ToggleCanvas(toggle);
            Time.timeScale = toggle ? 0 : 1;
        }

        private void UpdateSettings()
        {
            EngineSettings.UpdateSettings(m_engineSettingsObj);
            EffectsManager.UpdateSettings();
            LightManager.UpdateSettings();
            
            if (m_volumeProfile == null)
                return;
            
            bool hasBloom = m_volumeProfile.TryGet(out Bloom bloom);
            if (hasBloom)
                bloom.active = !SaveManager.SettingsData.DisableBloom;
        }
    }
}