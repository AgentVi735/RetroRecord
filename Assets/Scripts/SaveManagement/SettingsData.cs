using System;

namespace RetroRecord.SaveManagement
{
    [Serializable]
    public class SettingsData
    {
        public string Version;
        
        public float MusicVolume = 1;
        public float SfxVolume = 1;
        
        public double AudioOffset;

        public bool DisableEffects;
        public bool DisableBloom;
        
        public bool ShowFps;
        public uint FpsLimit;

        public string ControlsOverride;
    }
}