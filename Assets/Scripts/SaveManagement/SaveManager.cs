using System;
using System.IO;
using RetroRecord.Engine.Statistics;
using UnityEngine;

namespace RetroRecord.SaveManagement
{
    public static class SaveManager
    {
        public static SaveData SaveData;
        public static SettingsData SettingsData;

        private const string SAVE_DATA_FILE_NAME = "Save.txt";
        private const string SETTINGS_DATA_FILE_NAME = "Settings.txt";

        private static void CreateNewSaveData()
        {
            SaveData = new SaveData
            {
                Version = Application.version
            };
        }

        private static void CreateNewSettingsData()
        {
            SettingsData = new SettingsData
            {
                Version = Application.version
            };
        }

        public static void TryLoadSaves()
        {
            if (File.Exists(Path.Combine(Application.persistentDataPath, SAVE_DATA_FILE_NAME)))
                LoadSaveData();
            else
                CreateNewSaveData();
            
            if (File.Exists(Path.Combine(Application.persistentDataPath, SETTINGS_DATA_FILE_NAME)))
                LoadSettingsData();
            else
                CreateNewSettingsData();
        }

        private static void LoadSaveData()
        {
            string json = File.ReadAllText(Path.Combine(Application.persistentDataPath, SAVE_DATA_FILE_NAME));
            
            try
            {
                SaveData = (SaveData)JsonUtility.FromJson(json, typeof(SaveData));
            }
            catch (Exception e)
            {
                Debug.LogError($"Save file failed to load with exception: {e}");
                CreateNewSaveData();
            }
            
            if (SaveData == null)
                CreateNewSaveData();
            
            ValidateSaveVersion();
            
            SaveData.LoadScores();
        }

        private static void LoadSettingsData()
        {
            string json = File.ReadAllText(Path.Combine(Application.persistentDataPath, SETTINGS_DATA_FILE_NAME));
            
            try
            {
                SettingsData = (SettingsData)JsonUtility.FromJson(json, typeof(SettingsData));
            }
            catch (Exception e)
            {
                Debug.LogError($"Settings file failed to load with exception: {e}");
                CreateNewSettingsData();
            }
            
            ValidateSettingsVersion();
        }

        private static void SaveDataFile()
        {
            SaveData.UpdateScoresArray();
            
            string json = JsonUtility.ToJson(SaveData);
            
            try
            {
                File.WriteAllText(Path.Combine(Application.persistentDataPath, SAVE_DATA_FILE_NAME), json);
            }
            catch
            {
                Debug.LogError("Save data could not be saved");
            }
        }

        private static void SaveSettingsFile()
        {
            string json = JsonUtility.ToJson(SettingsData);
            
            try
            {
                File.WriteAllText(Path.Combine(Application.persistentDataPath, SETTINGS_DATA_FILE_NAME), json);
            }
            catch
            {
                Debug.LogError("Settings data could not be saved");
            }
        }

        public static void Dispose(bool shouldSave = false)
        {
            if (shouldSave)
            {
                if (SaveData != null)
                    SaveDataFile();
                if (SettingsData != null)
                    SaveSettingsFile();
            }

            SaveData = null;
            SettingsData = null;
        }

        public static void SaveSong(string songId, Statistics statistics)
        {
            uint prevScore = SaveData.GetScore(songId, statistics.Difficulty);

            if (prevScore > statistics.Score)
                return;
            
            SaveData.SongScoreData data = new()
            {
                Score = statistics.Score,
                PercentageNotesHit = (int)statistics.PercentageNotesHit,
                Difficulty = statistics.Difficulty
            };

            SaveData.SetScore(data, songId);
        }

        private static void ValidateSaveVersion()
        {
            if (string.IsNullOrEmpty(SaveData.Version))
                SaveData.Version = Application.version;
            
            if (SaveData is { Version: not null })
            {
                bool couldParse = Version.TryParse(SaveData.Version, out Version version);

                if (couldParse)
                {
                    if (version < Version.Parse("0.2"))
                        SaveData.ResetAllSongScores();
                }
            }
            
            SaveData.Version = Application.version;
        }

        private static void ValidateSettingsVersion()
        {
            SettingsData.Version = Application.version;
        }
    }
}