using UnityEngine;

namespace RetroRecord.General.Audio
{
    [CreateAssetMenu(menuName = "Data/Audio")]
    public class AudioData : ScriptableObject
    {
        [field: SerializeField]
        public AudioClip ButtonClick { get; private set; }

        [field: SerializeField]
        public AudioClip SliderMove { get; private set; }

        [field: SerializeField]
        public AudioClip StoreEnter { get; private set; }

        [field: SerializeField]
        public AudioClip VinylMove { get; private set; }

        [field: SerializeField]
        public AudioClip VinylGrab { get; private set; }

        [field: SerializeField]
        public AudioClip VinylPlay { get; private set; }

        [field: SerializeField]
        public AudioClip MissNote { get; private set; }
    }
}