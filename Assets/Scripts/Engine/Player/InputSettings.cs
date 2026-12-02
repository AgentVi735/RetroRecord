using UnityEngine;
using UnityEngine.InputSystem;

namespace RetroRecord.Engine.Player
{
    [CreateAssetMenu(menuName = "Settings/Input")]
    public class InputSettings : ScriptableObject
    {
        public InputActionReference[] LaneInputReferences;

        public InputActionReference PauseAction;
    }
}