using RetroRecord.Engine.Chart;
using UnityEngine;

namespace RetroRecord.Engine.Settings
{
    public class EngineSettings
    {
        public const int RESOLUTION = 192;

        public static Song Song;

        public static Difficulty Difficulty = Difficulty.Hard;
        public static DifficultySettings CurrentDifficultySettings;

        public static float MinSecUntilNoteDespawn = 1;

        public static double NoteHitboxSec = 0.07;
        public static double PerfectHitboxSec = 0.035;
        public static float HighwaySpeed = 8;

        /// <summary>
        /// Ahead of time in seconds notes should spawn.
        /// </summary>
        public static float NoteSpawnDistance = 2;

        /// <summary>
        /// Threshold in seconds for when to show a cancelled sustain.
        /// </summary>
        public static double MinSecShowStopSustain = 0.1;

        [Range(0, 1)]
        public static float Volume = 1;

        public static double StartTime;

        public static float TimeAfterSong = 1;

        public static double AudioOffset;

        /// <summary>
        /// Beat count for lane colour change effects.
        /// 1 = Quarter beat, 2 = half beat, 4 = whole beat
        /// </summary>
        public static float LaneColorUpdateBeatCount = 1;

        /// <summary>
        /// Beat count for ShowSongName event.
        /// 1 = Quarter beat, 2 = half beat, 4 = whole beat
        /// </summary>
        public static float ShowSongNameBeatCount = 1;

        /// <summary>
        /// Beat count for ShowSongName event.
        /// 1 = Quarter beat, 2 = half beat, 4 = whole beat
        /// </summary>
        public static float ShowSongNameStayBeatCount = 4;

        public EngineSettings(EngineSettingsObj settingsObj)
        {
            Song = settingsObj.Song;
            Difficulty = settingsObj.Difficulty;
            Volume = settingsObj.Volume;
            StartTime = settingsObj.StartTime;

            CurrentDifficultySettings = Difficulty switch
            {
                Difficulty.Hard => settingsObj.HardSettings,
                Difficulty.Normal => settingsObj.NormalSettings,
                Difficulty.Easy => settingsObj.EasySettings,
                _ => CurrentDifficultySettings
            };

            if (CurrentDifficultySettings != null)
            {
                NoteHitboxSec = CurrentDifficultySettings.NoteHitboxSec > 0
                    ? CurrentDifficultySettings.NoteHitboxSec
                    : settingsObj.NoteHitboxInSec;
                PerfectHitboxSec = CurrentDifficultySettings.PerfectHitboxSec > 0
                    ? CurrentDifficultySettings.PerfectHitboxSec
                    : settingsObj.PerfectHitboxInSec;
                HighwaySpeed = CurrentDifficultySettings.HighwaySpeed > 0
                    ? CurrentDifficultySettings.HighwaySpeed
                    : settingsObj.HighwaySpeed;
            }
            else
            {
                NoteHitboxSec = settingsObj.NoteHitboxInSec;
                PerfectHitboxSec = settingsObj.PerfectHitboxInSec;
                HighwaySpeed = settingsObj.HighwaySpeed;
            }

            NoteSpawnDistance = settingsObj.NoteSpawnDistance;
            MinSecShowStopSustain = settingsObj.MinSecShowStopSustain;

            MinSecUntilNoteDespawn = settingsObj.MinSecUntilNoteDespawn;

            TimeAfterSong = settingsObj.TimeAfterSong;

            AudioOffset = settingsObj.AudioOffset;

            LaneColorUpdateBeatCount = settingsObj.LaneColourUpdateTimeCount;
            ShowSongNameBeatCount = settingsObj.ShowSongNameTimeCount;
            ShowSongNameStayBeatCount = settingsObj.ShowSongNameStayBeatCount;
        }

        public void UpdateSettings(EngineSettingsObj settingsObj)
        {
            Volume = settingsObj.Volume;
            AudioOffset = settingsObj.AudioOffset;
        }

        public void Dispose()
        {
            CurrentDifficultySettings = null;
            Song = null;
        }
    }
}