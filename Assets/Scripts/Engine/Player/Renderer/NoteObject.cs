using System;
using System.Collections;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using RetroRecord.Engine.Statistics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RetroRecord.Engine.Player.Renderer
{
    public class NoteObject : MonoBehaviour
    {
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        public Note Note { get; private set; }

        [SerializeField]
        private LineRenderer m_lineRenderer;

        [SerializeField]
        private MeshRenderer m_meshRenderer;

        [SerializeField]
        private Vector3 m_defaultRotation = new(-90, 0, 0);

        private NoteColor m_colors;

        private InputAction m_sustainAction;
        private bool m_isHoldingSustain;
        private float m_lanePos;
        private double m_sustainEndTime;

        private double m_sustainTime;

        public double DespawnTime { get; private set; }

        public void Initialize(NoteColor noteColor)
        {
            m_colors = noteColor;
        }
        
        public void Load(Note givenNote, Transform lane)
        {
            m_isHoldingSustain = false;
            Note = givenNote;
            Vector2 pos = new(lane.position.x, SyncTrack.TimeToYPos(Note.Time));
            m_lanePos = pos.x;
            transform.position = pos;
            m_sustainEndTime = Note.Time + Note.TimeSustainLength;
            DespawnTime = m_sustainEndTime + EngineSettings.MinSecUntilNoteDespawn;
            m_meshRenderer.material.color = m_colors.Notes.MainColor;
            m_meshRenderer.material.SetColor(EmissionColor, m_colors.Notes.MainEmissionColor);
            transform.rotation = Quaternion.Euler(m_defaultRotation);
            m_meshRenderer.enabled = true;
            m_sustainTime = 0;

            if (Note.TickSustainLength > 0)
            {
                float sustainHeight = SyncTrack.TimeToYPos(m_sustainEndTime);
                Vector3[] positions = new Vector3[2];
                positions[0] = new Vector3(pos.x, pos.y, 0);
                positions[1] = new Vector3(pos.x, sustainHeight, 0);
                m_lineRenderer.SetPositions(positions);
                m_lineRenderer.material.color = m_colors.Sustains.MainColor;
                m_lineRenderer.material.SetColor(EmissionColor, m_colors.Sustains.MainEmissionColor);

                m_lineRenderer.enabled = true;
            }
            else
                m_lineRenderer.enabled = false;

            gameObject.SetActive(true);
        }

        public void Unload()
        {
            if (m_isHoldingSustain)
                EngineManager.s_Instance.HighwayRenderer.OnReleaseSustain(Note.Lane);
            m_isHoldingSustain = false;
            gameObject.SetActive(false);
            m_lineRenderer.enabled = false;
            if (m_sustainAction == null) return;
            m_sustainAction.canceled -= OnCancelledInput;
            m_sustainAction = null;
        }

        public void HitSustain(InputAction action)
        {
            m_isHoldingSustain = true;
            StartCoroutine(SustainLoop());
            m_sustainTime = 0;
            m_sustainAction = action;
            m_sustainAction.canceled += OnCancelledInput;
        }

        private IEnumerator SustainLoop()
        {
            while (m_isHoldingSustain)
            {
                if (m_sustainEndTime > SongPlayer.ConvertedCurrentInputTime)
                {
                    Vector3 pos = new(m_lanePos, SyncTrack.TimeToYPos(SongPlayer.ConvertedCurrentInputTime));
                    m_lineRenderer.SetPosition(0, pos);
                    transform.position = pos;
                }
                else
                {
                    Unload();
                    yield break;
                }

                m_sustainTime += Time.deltaTime;
                yield return null;
            }
        }

        private void OnCancelledInput(InputAction.CallbackContext ctx)
        {
            if (Math.Abs(Note.Time + Note.TimeSustainLength - SongPlayer.ConvertedCurrentInputTime) >
                EngineSettings.MinSecShowStopSustain)
                Miss();
            else
                Unload();

            ulong sustainTime = (ulong)Mathf.FloorToInt((float)(m_sustainTime * 1000));
            StatisticsManager.Instance.FinishSustain(sustainTime);

            if (m_sustainAction == null) return;
            m_sustainAction.canceled -= OnCancelledInput;
            m_sustainAction = null;
        }

        public void Miss()
        {
            if (m_isHoldingSustain)
                EngineManager.s_Instance.HighwayRenderer.OnReleaseSustain(Note.Lane);
            m_isHoldingSustain = false;
            m_meshRenderer.material.color = m_colors.Notes.MissedColor;
            m_meshRenderer.material.SetColor(EmissionColor, m_colors.Notes.MissedEmissionColor);
            m_meshRenderer.enabled = true;
            m_lineRenderer.material.color = m_colors.Sustains.MissedColor;
            m_lineRenderer.material.SetColor(EmissionColor, m_colors.Sustains.MissedEmissionColor);
        }

        private void OnDestroy()
        {
            if (m_sustainAction != null)
                m_sustainAction.canceled -= OnCancelledInput;
        }
    }
}