using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Views
{
    public class MainUi : UIBehaviour
    {
        [field: SerializeField] public TMP_Text HpText { get; private set; }
        [field: SerializeField] public GameObject GameOverWindow { get; private set; }
        [field: SerializeField] public TMP_Text ScoreText { get; private set; }
        [field: SerializeField] public Button RestartButton { get; private set; }
    }
}