using System;
using System.Collections;
using UnityEngine;

namespace RetroRecord.Library
{
    public class Clock : MonoBehaviour
    {
        [SerializeField]
        private Transform m_hourPointer;

        [SerializeField]
        private Transform m_minutePointer;

        private bool m_shouldLoop;

        public void Begin()
        {
            if (!m_shouldLoop)
                StartCoroutine(Loop());
        }

        public void Stop() => m_shouldLoop = false;

        private IEnumerator Loop()
        {
            m_shouldLoop = true;

            UpdatePointers();
            yield return new WaitForSecondsRealtime(63 - DateTime.Now.Second);

            while (m_shouldLoop)
            {
                UpdatePointers();
                yield return new WaitForSecondsRealtime(60);
            }
            
            UpdatePointers();
        }

        private void UpdatePointers()
        {
            DateTime currentTime = DateTime.Now;

            int currentHour = currentTime.Hour;
            if (currentHour > 12)
                currentHour -= 12;
            
            float hour = Mathf.Lerp(0, 360, currentHour / 12f);

            m_hourPointer.localRotation = Quaternion.Euler(0, 0, hour);

            float minute = Mathf.Lerp(0, 360, currentTime.Minute / 60f);

            m_minutePointer.localRotation = Quaternion.Euler(0, 0, minute);
        }
    }
}