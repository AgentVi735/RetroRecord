using System;
using UnityEngine;

namespace RetroRecord.Engine.Chart.Events
{
    [Serializable]
    public class ShowSongInfoEvent : SongItem
    {
        public override SongItemType GetItemType() => SongItemType.ShowSongInfo;

        [SerializeField]
        public SongInfo Info;
        
        public new static ShowSongInfoEvent Clone(SongItem item)
        {
            ShowSongInfoEvent newItem = new()
            {
                Tick = item.Tick,
                Time = item.Time
            };
            return newItem;
        }
        
        public static ShowSongInfoEvent Clone(ShowSongInfoEvent item)
        {
            ShowSongInfoEvent newItem = new()
            {
                Tick = item.Tick,
                Time = item.Time
            };
            return newItem;
        }
    }
}