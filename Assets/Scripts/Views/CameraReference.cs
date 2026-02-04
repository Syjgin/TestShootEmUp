using UnityEngine;

namespace Views
{
    public class CameraReference : MonoBehaviour
    {
        [field: SerializeField] public Camera Camera { get; private set; }
    }
}