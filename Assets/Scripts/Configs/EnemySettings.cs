using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "EnemySettings", menuName = "Configs/Enemy Settings", order = 2)]
    public class EnemySettings : ScriptableObject
    {
        [Header("Health Settings")]
        [field: SerializeField] public int MaxHealth { get; private set; } = 100;
        
        [Header("Movement Settings")]
        [field: SerializeField] public float Speed { get; private set; } = 6f;
        
        [Header("Combat Settings")]
        [field: SerializeField] public int Damage { get; private set; } = 5;
        [field: SerializeField] public int DamageDistance { get; private set; } = 2;
        [field: SerializeField] public int DamageInterval { get; private set; } = 1;
        
        [Header("Spawn Settings")]
        [field: SerializeField] public float SpawnInterval { get; private set; } = 7f;
        
        [Header("Loot Settings")]
        [field: SerializeField] public float CoinDropChance { get; private set; } = 0.5f;

    }
}