using RetroRecord.Engine.Settings;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace RetroRecord.Engine.Player
{
    public class SongPlayer
    {
        private readonly EngineManager m_engineManager;

        public static SongPlayer Instance;

        /// <summary>
        /// The current Audio Time, used for visual times.
        /// </summary>
        public static double CurrentAudioTime { get; private set; }

        private double CurrentInputTime;
        public static double InputTimeOffset { get; private set; }

        /// <summary>
        /// The current Input Time, used for checking input times.
        /// </summary>
        public static double ConvertedCurrentInputTime { get; private set; }

        public double AudioOffset { get; private set; }

        public bool HasStarted { get; private set; }
        public bool HasFinished { get; private set; }

        public static double SongTime;

        public SongPlayer(EngineManager engineManager)
        {
            m_engineManager = engineManager;
            Instance = this;
            LoadSong();
        }

        public void Dispose()
        {
            Instance = null;
            CurrentAudioTime = 0;
            InputTimeOffset = 0;
            ConvertedCurrentInputTime = 0;
            SongTime = 0;
        }

        private void LoadSong()
        {
            HasStarted = false;
            CurrentAudioTime = 0;
            CurrentInputTime = 0;
            InputTimeOffset = 0;
            ConvertedCurrentInputTime = 0;
            HasFinished = false;
            m_engineManager.BassAudioPlayer.Load(EngineSettings.Song.SongInfo.Audio);

            SongTime = m_engineManager.BassAudioPlayer.Length;
        }

        public void StartMusic()
        {
            HasStarted = true;
            m_engineManager.BassAudioPlayer.Play();

            InputTimeOffset = InputState.currentTime - EngineSettings.StartTime;
            AudioOffset = EngineSettings.StartTime + EngineSettings.AudioOffset;
            UpdateTimes();
        }

        private void UpdateTimes()
        {
            CurrentInputTime = InputState.currentTime;
            ConvertedCurrentInputTime = CurrentInputTime - InputTimeOffset;
            CurrentAudioTime = m_engineManager.BassAudioPlayer.PlaybackPosition;
        }

        public void UpdateOffsets()
        {
            AudioOffset = EngineSettings.StartTime + EngineSettings.AudioOffset;
            UpdateTimes();
            InputTimeOffset = InputState.currentTime - CurrentAudioTime;
            UpdateTimes();
        }

        public void ManualUpdate()
        {
            if (!HasStarted)
                return;

            UpdateTimes();
            
            if (CurrentAudioTime >= SongTime)
                Finished();
        }

        private void Finished()
        {
            HasFinished = true;
            HasStarted = false;
            EngineManager.s_Instance.Finished();
        }
    }
}