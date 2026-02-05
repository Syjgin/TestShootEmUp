using System;
using UnityEngine;

namespace Views
{
    public class TriggerableObject : MovableObject, IDisposable
    {
        public delegate void OnTriggerDelegate(TriggerableObject currentObject, int otherInstanceId, bool isEnter);
        public event OnTriggerDelegate TriggeredEvent;
        
        private void OnTriggerEnter(Collider other)
        {
            TriggeredEvent?.Invoke(this, other.GetInstanceID(), true);
        }
        
        private void OnTriggerExit(Collider other)
        {
            TriggeredEvent?.Invoke(this, other.GetInstanceID(), false);
        }

        public void Dispose()
        {
            TriggeredEvent = null;
        }
    }
}