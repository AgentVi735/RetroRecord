using RetroRecord.General;
using UnityEngine;

namespace RetroRecord.Library.UI
{
    public class Menu : MonoBehaviour, IToggleable
    {
        public virtual void Toggle(bool toggle)
        {
            gameObject.SetActive(toggle);
        }
    }
}