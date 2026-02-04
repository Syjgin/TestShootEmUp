using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "HeroSettings", menuName = "Configs/Hero Settings", order = 1)]
    public class HeroSettings : ScriptableObject
    {
        [Header("Health Settings")]
        [field: SerializeField] public int MaxHealth { get; private set; } = 100;
        
        [Header("Movement Settings")]
        [field: SerializeField] public float MovementSpeed { get; private set; } = 5f;
        
        [Header("Combat Settings")]
        [field: SerializeField] public float ShootInterval { get; private set; } = 1f;
        [field: SerializeField] public float ShootSpeed { get; private set; } = 10f;
        [field: SerializeField] public int ShootDamage { get; private set; } = 25;
        
        [Header("Interaction Settings")]
        [field: SerializeField] public float CoinPickupRadius { get; private set; } = 2f;
    }
}