using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using Systems.Utils;
using UnityEngine;
using Views;

namespace Systems.Bullet
{
    public class BulletSpawnSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<MovableObject> _heroPool;
        private ObjectPool<MovableObject> _enemyPool;
        private ObjectPool<TriggerableObject> _bulletPool;
        private EcsPool<LastAttackTimestamp> _lastAttackTimestampPool;
        private EcsPool<GameState> _gameStatePool;
        private EcsPool<Components.Bullet> _bulletPoolComponent;
        private EcsPool<BulletCreated> _bulletCreatedPool;
        private EcsFilter _lastAttackTimeFilter;
        private EcsFilter _gameStateFilter;
        private EcsFilter _enemyFilter;
        private EcsFilter _heroFilter;
        private EcsWorld _world;
        private float _shootInterval;
        private const float SPAWN_DISTANCE = 0.1f;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();

            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.BULLET, out _bulletPool);

            _shootInterval = sharedData.HeroSettings.ShootInterval;

            _lastAttackTimestampPool = _world.GetPool<LastAttackTimestamp>();
            _gameStatePool = _world.GetPool<GameState>();
            _bulletPoolComponent = _world.GetPool<Components.Bullet>();
            _bulletCreatedPool = _world.GetPool<BulletCreated>();

            _lastAttackTimeFilter = _world.Filter<LastAttackTimestamp>().Inc<Components.Hero>().End();
            _gameStateFilter = _world.Filter<GameState>().End();
            _enemyFilter = _world.Filter<Components.Enemy>().Exc<Dead>().End();
            _heroFilter = _world.Filter<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!GameUtils.IsGameRunning(_gameStateFilter, _gameStatePool))
                return;

            var currentTime = Time.timeSinceLevelLoad;

            if (_lastAttackTimeFilter.GetEntitiesCount() == 0)
            {
                foreach (var entity in _heroFilter)
                {
                    _lastAttackTimestampPool.Add(entity).Set(currentTime);    
                }
                return;
            }

            float lastSpawnTime = 0f;
            foreach (var entity in _lastAttackTimeFilter)
            {
                ref var timestamp = ref _lastAttackTimestampPool.Get(entity);
                lastSpawnTime = timestamp.Timestamp;
                break;
            }

            if (currentTime - lastSpawnTime < _shootInterval)
                return;

            MovableObject heroPrefab = null;
            foreach (var entity in _heroFilter)
            {
                if (_heroPool.TryGetObjectByEntity(entity, out heroPrefab))
                    break;
            }

            if (heroPrefab == null)
                return;

            var heroPosition = heroPrefab.transform.position;
            MovableObject nearestEnemy = null;
            float minDistance = float.MaxValue;

            foreach (var entity in _enemyFilter)
            {
                if (_enemyPool.TryGetObjectByEntity(entity, out var enemyPrefab))
                {
                    var distance = Vector3.Distance(heroPosition, enemyPrefab.transform.position);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestEnemy = enemyPrefab;
                    }
                }
            }

            if (nearestEnemy == null)
                return;

            var bulletEntity = _world.NewEntity();
            _bulletPoolComponent.Add(bulletEntity);

            var bulletPrefab = _bulletPool.CreateObject(bulletEntity);

            var enemyPosition = nearestEnemy.transform.position;
            var direction = enemyPosition - heroPosition;
            direction.y = 0;

            var spawnPosition = heroPosition + new Vector3(direction.normalized.x * SPAWN_DISTANCE, 0, direction.normalized.z * SPAWN_DISTANCE);
            bulletPrefab.transform.position = spawnPosition;

            if (direction != Vector3.zero)
            {
                bulletPrefab.transform.rotation = Quaternion.LookRotation(direction);
            }

            _bulletCreatedPool.Add(bulletEntity);

            foreach (var entity in _lastAttackTimeFilter)
            {
                _lastAttackTimestampPool.Get(entity).Set(currentTime);
                break;
            }
        }
    }
}
