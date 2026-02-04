using UnityEngine;

namespace Views
{
    public class TriggerableObject : MovableObject
    {
        public delegate void OnTriggerDelegate(Collider other, bool isEnter);
        public event OnTriggerDelegate TriggeredEvent;
        
        private void OnTriggerEnter(Collider other)
        {
            TriggeredEvent?.Invoke(other, true);
        }
        
        private void OnTriggerExit(Collider other)
        {
            TriggeredEvent?.Invoke(other, false);
        }
    }
}