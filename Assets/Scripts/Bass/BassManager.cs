using ManagedBass;
using UnityEngine;

namespace RetroRecord.Audio
{
    public class BassManager
    {
        public BassManager()
        {
            Initialize();
        }

        private bool IsInitialised { get; set; }

        private void Initialize()
        {
            IsInitialised = Bass.Init();

            if (!IsInitialised)
            {
                Debug.LogError(
                    "BASS initialization failed: " + Bass.LastError
                );
            }
            else
            {
                Debug.Log("BASS initialized successfully");
            }
        }

        public void Dispose()
        {
            if (!IsInitialised) return;
            Bass.Free();
            IsInitialised = false;
        }
    }
}