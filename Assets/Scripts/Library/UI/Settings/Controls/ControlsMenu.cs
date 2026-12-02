using RetroRecord.General.UI;
using RetroRecord.SaveManagement;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RetroRecord.Library.UI.Settings.Controls
{
    public class ControlsMenu : Menu
    {
        [SerializeField]
        private SettingsMenuManager m_settingsMenuManager;

        [SerializeField]
        private InputActionAsset m_inputActionAsset;

        [SerializeField]
        private ControlField[] m_controlFields;
        
        [SerializeField]
        private UIButton m_returnButton;

        [SerializeField]
        private GameObject m_rebindingOverlay;

        [SerializeField]
        private TMP_Text m_rebindingActionText;

        private InputActionRebindingExtensions.RebindingOperation m_rebindingOperation;

        public void OnReturnButton()
        {
            Toggle(false);
            m_settingsMenuManager.Toggle(true);
        }

        public void OnResetButton()
        {
            foreach (ControlField field in m_controlFields)
            {
                field.ResetAction();
            }
        }

        private void LoadFields()
        {
            foreach (ControlField field in m_controlFields)
            {
                field.Load(this);
            }
        }
        
        public override void Toggle(bool toggle)
        {
            base.Toggle(toggle);
            if (toggle)
                LoadFields();
        }

        public void RebindAction(InputAction action, ControlField field)
        {
            bool actionWasEnabled = action.enabled;
            if (actionWasEnabled)
                action.actionMap.Disable();

            m_rebindingOperation = action.PerformInteractiveRebinding()
                .OnCancel(_ =>
                {
                    OnCancelRebinding(field);
                    Dispose();
                })
                .WithActionEventNotificationsBeingSuppressed()
                .OnComplete(_ =>
                {
                    OnCompleteRebinding(field);
                    Dispose();
                });

            m_rebindingActionText.text = action.name;
            m_rebindingOverlay.SetActive(true);

            m_rebindingOperation.Start();
            return;

            void Dispose()
            {
                m_rebindingOperation?.Dispose();
                m_rebindingOperation = null;
                
                if (actionWasEnabled)
                    action.actionMap.Enable();
            }
        }

        public void OnCancelButton()
        {
            m_rebindingOperation?.Cancel();
        }
        
        private void OnCancelRebinding(ControlField field)
        {
            FinishRebind(field);
        }

        private void OnCompleteRebinding(ControlField field)
        {
            FinishRebind(field);
        }
        
        private void FinishRebind(ControlField field)
        {
            m_rebindingOverlay.SetActive(false);
            field.UpdateKeyText();
        }

        public void Save()
        {
            SaveManager.SettingsData.ControlsOverride = m_inputActionAsset.SaveBindingOverridesAsJson();
        }

        public void Load()
        {
            m_inputActionAsset.LoadBindingOverridesFromJson(SaveManager.SettingsData.ControlsOverride);
        }
    }
}