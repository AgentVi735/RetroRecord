using UnityEngine;

namespace RetroRecord.Library.UI
{
    public class Menu : MonoBehaviour
    {
        public virtual void Toggle(bool toggle)
        {
            gameObject.SetActive(toggle);
        }
    }
}