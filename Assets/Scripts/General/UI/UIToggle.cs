using System.Collections;
using RetroRecord.General.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using AudioType = RetroRecord.General.Audio.AudioType;

namespace RetroRecord.General.UI
{
    public class UIToggle : Toggle
    {
        [Header("Object References")]
        [SerializeField]
        protected RectTransform m_rectTransform;

        [Header("Scale")]
        private Vector3 m_defaultScale;

        [SerializeField]
        private Vector3 m_hoverScale = new(1.1f, 1.1f, 1.1f);

        [SerializeField]
        private float m_scaleTime = 0.1f;

        private float m_scaleLerpIndex;
        private Coroutine m_scaleCoroutine;

        [Header("Options")]
        [SerializeField]
        private bool m_shouldScale = true;
        
        private bool CanPress() => IsActive() && IsInteractable();

        protected override void Awake()
        {
#if UNITY_EDITOR
            if (m_rectTransform == null)
                m_rectTransform = GetComponent<RectTransform>();
            
            if (!Application.isPlaying)
                return;
#endif
            base.Awake();
            if (m_shouldScale)
                m_defaultScale = m_rectTransform.localScale;
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (!CanPress())
                return;
            if (m_shouldScale)
                ChangeScale(true);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            if (!CanPress())
                return;
            if (m_shouldScale)
                ChangeScale(false);
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
            
            Press();
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            Press();

            if (!CanPress())
                return;

            DoStateTransition(SelectionState.Pressed, false);
            if (gameObject.activeInHierarchy)
                StartCoroutine(OnFinishSubmit());
        }

        private IEnumerator OnFinishSubmit()
        {
            var fadeTime = colors.fadeDuration;
            var elapsedTime = 0f;

            while (elapsedTime < fadeTime)
            {
                elapsedTime += Time.unscaledDeltaTime;
                yield return null;
            }

            DoStateTransition(currentSelectionState, false);
        }

        private void Press()
        {
            if (!CanPress())
                return;
            
            isOn = !isOn;

            if (m_shouldScale)
                ChangeScale(false);
            
            AudioManager.PlayOneShot(AudioType.ButtonClick);
        }

        public override void OnSelect(BaseEventData eventData)
        {
            if (m_shouldScale)
                ChangeScale(true);
            base.OnSelect(eventData);
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            if (m_shouldScale)
                ChangeScale(false);
            base.OnDeselect(eventData);
        }

        private void ChangeScale(bool toggle)
        {
            if (!m_shouldScale)
                return;
            if (m_scaleCoroutine != null)
                StopCoroutine(m_scaleCoroutine);
            if (gameObject.activeInHierarchy)
                m_scaleCoroutine = StartCoroutine(LerpScaleCoroutine(toggle));
            else
                m_rectTransform.localScale = toggle ? m_hoverScale : m_defaultScale;
        }

        private IEnumerator LerpScaleCoroutine(bool toggle)
        {
            Vector3 startScale = m_rectTransform.localScale;
            Vector3 endScale = toggle ? m_hoverScale : m_defaultScale;

            if (m_scaleLerpIndex > 0)
                m_scaleLerpIndex = m_scaleTime - m_scaleLerpIndex;

            for (; m_scaleLerpIndex < m_scaleTime; m_scaleLerpIndex += Time.unscaledDeltaTime)
            {
                m_rectTransform.localScale = Vector3.Lerp(startScale, endScale, m_scaleLerpIndex / m_scaleTime);
                yield return null;
            }

            m_scaleLerpIndex = 0;

            m_rectTransform.localScale = endScale;
        }
    }
}