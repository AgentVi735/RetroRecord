using UnityEngine;

namespace RetroRecord.Engine.Chart
{
    [System.Serializable]
    public class SongInfo
    {
        [SerializeField]
        public string SongId;
        
        [SerializeField]
        public string SongName;
        
        [SerializeField]
        public Album Album;
        
        [SerializeField]
        public string OverrideArtist;
        
        [SerializeField]
        public string Charter;
        
        [SerializeField]
        public ushort Difficulty;

        [SerializeField]
        public string Genre;

        [SerializeField]
        public bool IsExplicit;
        
        [SerializeField]
        public AudioClip Audio;

        public static SongInfo Clone(SongInfo item)
        {
            SongInfo newItem = new()
            {
                SongId = item.SongId,
                SongName = item.SongName,
                Album = item.Album,
                OverrideArtist = item.OverrideArtist,
                Charter = item.Charter,
                Difficulty = item.Difficulty,
                Genre = item.Genre,
                IsExplicit = item.IsExplicit,
                Audio = item.Audio
            };
            return newItem;
        }

        public static SongInfo CloneLite(SongInfo item)
        {
            SongInfo newItem = new()
            {
                SongName = item.SongName,
                Album = item.Album,
                OverrideArtist = item.OverrideArtist,
                Charter = item.Charter
            };
            return newItem;
        }
    }
}