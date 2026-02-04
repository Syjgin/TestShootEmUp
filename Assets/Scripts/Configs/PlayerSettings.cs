using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "PlayerSettings", menuName = "Configs/Player Settings", order = 1)]
    public class PlayerSettings : ScriptableObject
    {
        [Header("Health Settings")]
        [field: SerializeField] public int MaxHealth { get; private set; } = 100;
        
        [Header("Movement Settings")]
        [field: SerializeField] public float MovementSpeed { get; private set; } = 5f;
        
        [Header("Combat Settings")]
        [field: SerializeField] public float ShootSpeed { get; private set; } = 1f;
        [field: SerializeField] public int ShootDamage { get; private set; } = 25;
        
        [Header("Interaction Settings")]
        [field: SerializeField] public float CoinPickupRadius { get; private set; } = 2f;
    }
}