using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RetroRecord.Library.UI.Settings.Controls
{
    public class ControlField : MonoBehaviour
    {
        private ControlsMenu m_controlsMenu;

        [SerializeField]
        private InputActionReference m_inputAction;

        [SerializeField]
        private TMP_Text m_keyText;

        [SerializeField]
        private TMP_Text m_actionText;

        [SerializeField]
        private string m_overrideActionText;

        public void Load(ControlsMenu menu)
        {
            m_controlsMenu = menu;
            m_actionText.text = string.IsNullOrEmpty(m_overrideActionText)
                ? m_inputAction.action.name
                : m_overrideActionText;
            UpdateKeyText();
        }

        public void UpdateKeyText()
        {
            m_keyText.text = m_inputAction.action.GetBindingDisplayString(0);
        }

        public void OnPress()
        {
            m_controlsMenu.RebindAction(m_inputAction.action, this);
        }

        public void ResetAction()
        {
            m_inputAction.action.RemoveBindingOverride(0);
            UpdateKeyText();
        }
        
#if UNITY_EDITOR
        private void OnDestroy()
        {
            m_inputAction.action.RemoveBindingOverride(0);
        }
#endif
    }
}