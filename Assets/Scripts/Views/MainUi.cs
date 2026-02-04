using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Views
{
    public class MainUi : UIBehaviour
    {
        [field: SerializeField] public TMP_Text HpText { get; private set; }
    }
}