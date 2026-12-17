using UnityEngine;

namespace RetroRecord.Library
{
    [CreateAssetMenu(menuName = "Data/Vinyl")]
    public class VinylData : ScriptableObject
    {
        [field: SerializeField]
        public GameObject VinylPrefab { get; private set; }
    }
}