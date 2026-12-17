using System;
using System.Linq;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using RetroRecord.General;
using RetroRecord.General.Audio;
using UnityEngine.InputSystem;

namespace RetroRecord.Engine.Player
{
    public class InputManager : IToggleable
    {
        private readonly EngineManager m_engineManager;

        private NoteGroup[] m_groups;

        private readonly InputSettings m_inputSettings;

        private Action<InputAction.CallbackContext>[] m_actionCallbacks;

        private NoteGroup NextGroup;
        private NoteGroup NextGroup2;
        private int m_groupIdx;

        public InputManager(EngineManager engineManager, InputSettings inputSettings)
        {
            m_engineManager = engineManager;
            m_inputSettings = inputSettings;
        }

        public void Initialize(NoteGroup[] givenGroups, int currentIdx)
        {
            m_groups = givenGroups;
            m_groupIdx = currentIdx;
            NextGroup = m_groups[m_groupIdx];
            if (m_groups.Length > 1)
            {
                if (m_groupIdx + 1 < m_groups.Length)
                    NextGroup2 = m_groupIdx < m_groups.Length ? m_groups[m_groupIdx + 1] : null;
                else
                    NextGroup2 = null;
            }
            m_actionCallbacks = new Action<InputAction.CallbackContext>[m_inputSettings.LaneInputReferences.Length];

            for (int i = 0; i < m_inputSettings.LaneInputReferences.Length; i++)
            {
                if (i < EngineSettings.CurrentDifficultySettings.StartingLane ||
                    i >= EngineSettings.CurrentDifficultySettings.LaneAmount +
                    EngineSettings.CurrentDifficultySettings.StartingLane)
                    continue;
                InputAction action = m_inputSettings.LaneInputReferences[i].action;
                int value = i;
                m_actionCallbacks[i] = context => OnLaneInput(context, value);
                action.performed += m_actionCallbacks[i];
                m_engineManager.HighwayRenderer.SetLaneAction(i, action);
            }

            m_inputSettings.PauseAction.action.performed += OnPause;
            m_inputSettings.PauseAction.action.actionMap.Enable();
        }

        public void Dispose()
        {
            m_inputSettings.PauseAction.action.actionMap.Disable();
            m_inputSettings.PauseAction.action.performed -= OnPause;
            if (m_actionCallbacks == null)
                return;
            for (int i = 0; i < m_inputSettings.LaneInputReferences.Length; i++)
            {
                if (i < EngineSettings.CurrentDifficultySettings.StartingLane ||
                    i >= EngineSettings.CurrentDifficultySettings.LaneAmount +
                    EngineSettings.CurrentDifficultySettings.StartingLane)
                    continue;
                InputAction action = m_inputSettings.LaneInputReferences[i].action;
                action.performed -= m_actionCallbacks[i];
            }
        }

        private void OnLaneInput(InputAction.CallbackContext ctx, int idx)
        {
            if (NextGroup == null)
                return;
            double time = ctx.time;

            double diff = Math.Abs(NextGroup.Time - (time - SongPlayer.InputTimeOffset));
            if (diff > EngineSettings.NoteHitboxSec)
                return;

            Note item = null;
            foreach (Note note in NextGroup.Notes)
            {
                if (note.WasHit || note.Lane != idx)
                    continue;
                item = note;
                note.WasHit = true;
                break;
            }

            if (item == null)
            {
                if (NextGroup2 == null)
                    return;

                diff = Math.Abs(NextGroup2.Time - (time - SongPlayer.InputTimeOffset));
                if (diff > EngineSettings.NoteHitboxSec)
                    return;

                Note item2 = NextGroup2.Notes.FirstOrDefault(a => a.Lane == idx && !a.WasHit);
                if (item2 == null)
                    return;

                item2.WasHit = true;
                m_engineManager.HighwayRenderer.HitNote(item2, ctx.action, diff < EngineSettings.PerfectHitboxSec);
                return;
            }


            m_engineManager.HighwayRenderer.HitNote(item, ctx.action, diff < EngineSettings.PerfectHitboxSec);

            int amt = NextGroup.Notes.Count(groupItem => groupItem.WasHit);
            if (amt == NextGroup.Notes.Length)
                MoveToNextGroup();
        }

        public void ManualUpdate()
        {
            if (!SongPlayer.Instance.HasStarted)
                return;

            if (NextGroup == null)
                return;

            while (NextGroup?.Time < SongPlayer.ConvertedCurrentInputTime - EngineSettings.NoteHitboxSec)
                MoveToNextGroup(true);
        }

        private void MoveToNextGroup(bool hasMissed = false)
        {
            if (hasMissed)
            {
                AudioManager.PlayOneShot(AudioType.MissNote);
                foreach (Note note in NextGroup.Notes)
                {
                    if (!note.WasHit)
                        m_engineManager.HighwayRenderer.MissNote(note);
                }
            }

            m_groupIdx++;
            if (m_groupIdx < m_groups.Length)
            {
                NextGroup = m_groups[m_groupIdx];
                NextGroup2 = m_groupIdx + 1 < m_groups.Length ? m_groups[m_groupIdx + 1] : null;
            }
            else
            {
                NextGroup = null;
                NextGroup2 = null;
            }
        }

        private static void OnPause(InputAction.CallbackContext ctx)
        {
            EngineManager.s_Instance.TogglePauseMenu(true);
        }

        public void Toggle(bool toggle)
        {
            if (toggle)
                m_inputSettings.PauseAction.action.actionMap.Enable();
            else
                m_inputSettings.PauseAction.action.actionMap.Disable();
        }
    }
}