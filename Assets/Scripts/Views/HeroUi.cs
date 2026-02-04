using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Views
{
    public class HeroUi : UIBehaviour
    {
        [field: SerializeField] public TMP_Text HpText { get; private set; }
    }
}