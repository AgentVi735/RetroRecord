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

namespace RetroRecord.Engine.Player
{
    public class EngineManager : MonoBehaviour
    {
        public static EngineManager s_Instance;

        [SerializeField]
        private RecordStoreManager m_recordStoreManager;
        
        [SerializeField]
        private RenderTexture m_renderTexture;

        [SerializeField]
        private GameObject m_gameParent;

        [SerializeField]
        private StatisticsDisplay m_statisticsDisplay;
        
        public EngineSettings EngineSettings { get; private set; }
        
        [SerializeField]
        private EngineSettingsObj m_engineSettingsObj;

        private BassManager BassManager { get; set; }

        public BassAudioPlayer BassAudioPlayer { get; private set; }
        
        public NotesManager NotesManager { get; private set; }

        public InputManager InputManager { get; private set; }
        
        [SerializeField]
        private InputSettings m_inputSettings;

        [SerializeField]
        public HighwayRenderer m_highwayRenderer;

        private SongPlayer SongPlayer { get; set; }

        [SerializeField]
        public LightManager m_lightManager;

        [SerializeField]
        public EffectsManager m_effectsManager;

        private StatisticsManager StatisticsManager { get; set; }

        [SerializeField]
        public SongInfoDisplay m_songInfoDisplay;

        [SerializeField]
        private SongDurationDisplay m_songDurationDisplay;

        [SerializeField]
        private bool m_autoStart;

        [SerializeField]
        private float m_delayUntilStart;

        private void Awake() => Initialize();

        private void Initialize()
        {
            s_Instance = this;
            m_recordStoreManager = FindAnyObjectByType<RecordStoreManager>();
            EngineSettings = new EngineSettings(m_engineSettingsObj);
            BassManager = new BassManager();
            BassAudioPlayer = new BassAudioPlayer();
            SongPlayer = new SongPlayer(this);
            m_highwayRenderer.InitializeLanes();
            m_lightManager.Initialize();
            StatisticsManager = new StatisticsManager();
            InputManager = new InputManager(this, m_inputSettings);
            NotesManager = new NotesManager(this);
            m_highwayRenderer.InitializeNotes(this);
            StartCoroutine(m_songInfoDisplay.Initialize(EngineSettings.Song.SongInfo));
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
            
            SongPlayer.ManualUpdate();
            NotesManager.ManualUpdate();
            m_highwayRenderer.ManualUpdate();
            m_lightManager.ManualUpdate();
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
            
            m_statisticsDisplay.Enable();
            SaveManager.SaveSong(EngineSettings.Song.SongInfo.SongId, StatisticsManager.Instance.Statistics);
            StatisticsManager.Dispose();
            StatisticsManager = null;
        }

        public void OnExitStatistics()
        {
            m_recordStoreManager.OnEndSong();
        }
    }
}