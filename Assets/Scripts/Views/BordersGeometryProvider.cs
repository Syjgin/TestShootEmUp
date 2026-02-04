using UnityEngine;

namespace Views
{
    public class BordersGeometryProvider : MonoBehaviour
    {
        [field: SerializeField] public BoxCollider[] Borders { get; private set; }
        [field: SerializeField] public Collider GroundCollider { get; private set; }
    }
}