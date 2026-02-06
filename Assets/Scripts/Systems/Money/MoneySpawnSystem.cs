using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using Views;

namespace Systems.Money
{
    public class MoneySpawnSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<MovableObject> _enemyPool;
        private ObjectPool<TriggerableObject> _moneyPool;
        private EcsFilter _deadEnemyFilter;
        private EcsPool<Components.Money> _moneyPoolComponent;
        private EcsPool<MoneyCreated> _moneyCreatedPool;
        private float _coinDropChance;
        private EcsWorld _world;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();

            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.MONEY, out _moneyPool);

            _coinDropChance = sharedData.EnemySettings.CoinDropChance;

            _moneyPoolComponent = _world.GetPool<Components.Money>();
            _moneyCreatedPool = _world.GetPool<MoneyCreated>();
            _deadEnemyFilter = _world.Filter<Components.Enemy>().Inc<Dead>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _deadEnemyFilter)
            {
                if (!(Random.value <= _coinDropChance)) continue;
                if (!_enemyPool.TryGetObjectByEntity(entity, out var enemyObject)) continue;
                var spawnPosition = enemyObject.transform.position;
                        
                var moneyEntity = _world.NewEntity();
                _moneyPoolComponent.Add(moneyEntity);
                        
                var moneyObject = _moneyPool.CreateObject(moneyEntity);
                moneyObject.transform.position = spawnPosition;
                        
                _moneyCreatedPool.Add(moneyEntity);
            }
        }
    }
}
