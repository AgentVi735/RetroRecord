using System;

namespace RetroRecord.SaveManagement
{
    [Serializable]
    public class SettingsData
    {
        public float MusicVolume = 1;
        public double AudioOffset;

        public string ControlsOverride;
    }
}