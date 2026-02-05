using System;
using UnityEngine;

namespace Views
{
    public class TriggerableObject : MovableObject, IDisposable
    {
        public delegate void OnTriggerDelegate(TriggerableObject currentObject, Collider otherCollider, bool isEnter);
        public event OnTriggerDelegate TriggeredEvent;
        
        private void OnTriggerEnter(Collider other)
        {
            TriggeredEvent?.Invoke(this, other, true);
        }
        
        private void OnTriggerExit(Collider other)
        {
            TriggeredEvent?.Invoke(this, other, false);
        }

        public void Dispose()
        {
            TriggeredEvent = null;
        }
    }
}