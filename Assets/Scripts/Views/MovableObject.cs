using UnityEngine;

namespace Views
{
    public class MovableObject : MonoBehaviour
    {
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
    }
}