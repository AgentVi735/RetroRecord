using System.Collections.Generic;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using RetroRecord.Engine.Statistics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RetroRecord.Engine.Player.Renderer
{
    public class HighwayRenderer : MonoBehaviour
    {
        private EngineManager m_engineManager;
        
        [SerializeField]
        private LaneSettings[] m_laneSettings;
        
        [SerializeField]
        private Transform m_cam;

        [SerializeField]
        private float m_camOffset;

        [SerializeField]
        private Transform m_notePoolParent;

        [SerializeField]
        private NoteObject m_noteObjectPrefab;

        [SerializeField]
        private int m_amountOfNotesToPool;

        private List<NoteObject> m_activeNotes;
        private List<NoteObject> m_pooledNotes;

        [SerializeField]
        private Transform m_beatlinePoolParent;

        [SerializeField]
        private BeatlineObject m_beatlineObjectPrefab;

        [SerializeField]
        private int m_amountOfBeatlinesToPool;

        private List<BeatlineObject> m_activeBeatlines;
        private List<BeatlineObject> m_pooledBeatlines;

        [SerializeField]
        private float m_ySpawnPos;

        public HighwayLane[] Lanes;

        [SerializeField]
        private NoteColor m_defaultNoteColors;

        [SerializeField]
        private BeatlineColor m_defaultBeatlineColors;

        [SerializeField]
        private float m_yEndPos;

        [SerializeField]
        private Transform m_hitboxTransform;

        [SerializeField]
        private Transform m_perfectHitboxTransform;

        public void InitializeLanes()
        {
            LaneSettings[] overrideSettings = null;
            if (EngineSettings.Song.Customisation.OverrideLanes != null)
                overrideSettings = EngineSettings.Song.Customisation.OverrideLanes;
            
            if (overrideSettings is { Length: > 0 })
            {
                if (m_laneSettings.Length < overrideSettings.Length)
                {
                    LaneSettings[] tempSettings = m_laneSettings;
                    m_laneSettings = new LaneSettings[overrideSettings.Length];
                    for (int i = 0; i < tempSettings.Length; i++)
                        m_laneSettings[i] = tempSettings[i];
                }
                
                for (int i = 0; i < overrideSettings.Length; i++)
                {
                    if (overrideSettings[i] == null) continue;
                    m_laneSettings[i] = overrideSettings[i];
                }
            }
            
            for (int i = 0; i < Lanes.Length; i++)
            {
                HighwayLane lane = Lanes[i];
                LaneSettings settings;
                if (EngineSettings.CurrentDifficultySettings.StartingLane >= 2)
                    settings = m_laneSettings[0];
                else
                    settings = lane.Idx < 4 ? m_laneSettings[0] : m_laneSettings[1];
                if (i >= EngineSettings.CurrentDifficultySettings.StartingLane &&
                    i < EngineSettings.CurrentDifficultySettings.LaneAmount +
                    EngineSettings.CurrentDifficultySettings.StartingLane)
                    lane.Initialize(true, settings);
                else
                    lane.Initialize(false, settings);
            }

            float xScale = EngineSettings.CurrentDifficultySettings.LaneAmount * 1.5f +
                           (EngineSettings.CurrentDifficultySettings.AreLanesInMiddle ? 0.25f : 1.25f);
            m_hitboxTransform.localScale = new Vector3(xScale, SyncTrack.TimeToYPos(EngineSettings.NoteHitboxSec), 1);
            m_perfectHitboxTransform.localScale =
                new Vector3(xScale, SyncTrack.TimeToYPos(EngineSettings.PerfectHitboxSec), 1);

            UpdatePos(0);
        }
        
        public void InitializeNotes(EngineManager engineManager)
        {
            m_engineManager = engineManager;
            
            NoteColor noteColor = m_defaultNoteColors;
            if (EngineSettings.Song.Customisation.OverrideNoteColors != null)
                noteColor = EngineSettings.Song.Customisation.OverrideNoteColors;
            
            m_pooledNotes = new List<NoteObject>();
            for (int i = 0; i < m_amountOfNotesToPool; i++)
            {
                NoteObject tmp = Instantiate(m_noteObjectPrefab, m_notePoolParent);
                tmp.gameObject.SetActive(false);
                tmp.Initialize(noteColor);
                m_pooledNotes.Add(tmp);
            }

            m_activeNotes = new List<NoteObject>();
            
            BeatlineColor beatlineColor = m_defaultBeatlineColors;
            if (EngineSettings.Song.Customisation.OverrideBeatlineColors != null)
                beatlineColor = EngineSettings.Song.Customisation.OverrideBeatlineColors;
            
            m_pooledBeatlines = new List<BeatlineObject>();
            for (int i = 0; i < m_amountOfBeatlinesToPool; i++)
            {
                BeatlineObject tmp = Instantiate(m_beatlineObjectPrefab, m_beatlinePoolParent);
                tmp.Initialize(beatlineColor);
                m_pooledBeatlines.Add(tmp);
            }

            m_activeBeatlines = new List<BeatlineObject>();

            m_engineManager.NotesManager.OnNoteSpawn += SpawnNote;
        }

        public void SetLaneAction(int idx, InputAction action) => Lanes[idx].SetActionEvents(action);

        private NoteObject GetPooledNote()
        {
            for (int i = 0; i < m_amountOfNotesToPool; i++)
            {
                if (!m_pooledNotes[i].gameObject.activeInHierarchy)
                    return m_pooledNotes[i];
            }

            return null;
        }

        private BeatlineObject GetPooledBeatline()
        {
            for (int i = 0; i < m_amountOfBeatlinesToPool; i++)
            {
                if (!m_pooledBeatlines[i].gameObject.activeInHierarchy)
                    return m_pooledBeatlines[i];
            }

            return null;
        }

        private void SpawnNote(Note note)
        {
            if (m_activeNotes.Count == m_amountOfNotesToPool)
                return;
            NoteObject obj = GetPooledNote();
            obj.Load(note, Lanes[note.Lane].transform);
            m_activeNotes.Add(obj);
        }

        public void SpawnBeatline(Beatline beatline)
        {
            if (m_activeBeatlines.Count == m_amountOfBeatlinesToPool)
                return;
            BeatlineObject obj = GetPooledBeatline();
            obj.Load(beatline);
            m_activeBeatlines.Add(obj);
        }

        public void ManualUpdate()
        {
            if (!SongPlayer.Instance.HasStarted) return;

            for (int i = 0; i < m_activeNotes.Count; i++)
            {
                NoteObject note = m_activeNotes[i];
                if (!(note.DespawnTime < SongPlayer.ConvertedCurrentInputTime)) continue;
                note.Unload();
                m_activeNotes.Remove(note);
            }

            for (int i = 0; i < m_activeBeatlines.Count; i++)
            {
                BeatlineObject beatline = m_activeBeatlines[i];
                if (!(beatline.Time < SongPlayer.ConvertedCurrentInputTime)) continue;
                beatline.Unload();
                m_activeBeatlines.Remove(beatline);
            }

            foreach (HighwayLane lane in Lanes)
            {
                if (lane.isActiveAndEnabled)
                    lane.ManualUpdate();
            }
        }

        public void UpdatePos(float newPos) => m_cam.position = new Vector3(0, newPos + m_camOffset, -10);

        public void HitNote(Note item, InputAction action, bool isPerfect)
        {
            StatisticsManager.Instance.HitNote(isPerfect);
            foreach (NoteObject note in m_activeNotes)
            {
                if (note.Note.Tick != item.Tick || note.Note.Lane != item.Lane)
                    continue;
                if (item.TickSustainLength > 0)
                {
                    note.HitSustain(action);
                    Lanes[item.Lane].OnNoteHit(isPerfect, true);
                }
                else
                {
                    note.Unload();
                    m_activeNotes.Remove(note);
                    Lanes[item.Lane].OnNoteHit(isPerfect, false);
                }

                return;
            }
        }

        public void MissNote(Note item)
        {
            StatisticsManager.Instance.MissNote();
            foreach (NoteObject note in m_activeNotes)
            {
                if (note.Note.Tick != item.Tick || note.Note.Lane != item.Lane) continue;
                note.Miss();

                return;
            }
        }

        public void ChangeLaneLayout(string lanesLayout)
        {
            foreach (HighwayLane lane in Lanes)
            {
                bool couldParse = int.TryParse($"{lanesLayout[lane.Idx]}", out int idx);
                if (!couldParse)
                {
                    Debug.LogError($"Couldn't parse laneLayout to int. Lane idx: {lane.Idx} | Layout: {lanesLayout}");
                    continue;
                }
                LaneSettings settings = m_laneSettings[idx];
                lane.ChangeColor(settings);
            }
        }

        public void OnReleaseSustain(int laneIdx)
        {
            Lanes[laneIdx].OnSustainRelease();
        }
    }
}