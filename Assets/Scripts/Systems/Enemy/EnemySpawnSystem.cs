using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using Views;

namespace Systems.Enemy
{
    public class EnemySpawnSystem : IEcsInitSystem, IEcsRunSystem
    {
        private BordersGeometryProvider _bordersGeometryProvider;
        private ObjectPool<MovableObject> _heroPrefabPool;
        private ObjectPool<MovableObject> _enemyPool;
        private EcsPool<Components.Enemy> _enemyComponentPool;
        private EcsPool<LastEnemySpawnTimestamp> _lastSpawnTimestampPool;
        private EcsPool<GameState> _gameStatePool;
        private EcsFilter _lastSpawnFilter;
        private EcsFilter _gameStateFilter;
        private EcsFilter _heroFilter;
        
        private float _spawnInterval;
        private float _spawnDistanceFromHero;
        private EcsWorld _world;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();
            _bordersGeometryProvider = sharedData.BordersGeometryProvider;
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPrefabPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            
            _spawnInterval = sharedData.EnemySettings.SpawnInterval;
            _spawnDistanceFromHero = sharedData.EnemySettings.SpawnDistanceFromHero;
            
            var world = systems.GetWorld();
            _enemyComponentPool = world.GetPool<Components.Enemy>();
            _lastSpawnTimestampPool = world.GetPool<LastEnemySpawnTimestamp>();
            _gameStatePool = world.GetPool<GameState>();
            _lastSpawnFilter = world.Filter<LastEnemySpawnTimestamp>().End();
            _gameStateFilter = world.Filter<GameState>().End();
            _heroFilter = world.Filter<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (_gameStateFilter.GetEntitiesCount() > 0)
            {
                foreach (var gameStateEntity in _gameStateFilter)
                {
                    ref var gameState = ref _gameStatePool.Get(gameStateEntity);
                    if (!gameState.IsRunning)
                        return;
                }
            }
            else
            {
                return;
            }

            var currentTime = Time.timeSinceLevelLoad;
            float lastSpawnTime = 0f;
            bool hasLastSpawn = false;
            
            foreach (var entity in _lastSpawnFilter)
            {
                ref var timestamp = ref _lastSpawnTimestampPool.Get(entity);
                lastSpawnTime = timestamp.Timestamp;
                hasLastSpawn = true;
                break;
            }

            if (hasLastSpawn && (currentTime - lastSpawnTime) < _spawnInterval)
                return;

            Vector3 heroPosition = Vector3.zero;
            bool foundHero = false;
            foreach (var entity in _heroFilter)
            {
                if (_heroPrefabPool.TryGetObjectByEntity(entity, out var heroPrefab))
                {
                    heroPosition = heroPrefab.transform.position;
                    foundHero = true;
                    break;
                }
            }

            if (!foundHero)
                return;
            
            Vector3? spawnPosition = FindValidSpawnPosition(heroPosition);
            if (!spawnPosition.HasValue)
                return;

            var enemyEntity = _world.NewEntity();
            _enemyComponentPool.Add(enemyEntity);
            
            var enemyPrefab = _enemyPool.CreateObject(enemyEntity);
            enemyPrefab.transform.position = spawnPosition.Value;

            if (_lastSpawnFilter.GetEntitiesCount() > 0)
            {
                foreach (var entity in _lastSpawnFilter)
                {
                    _lastSpawnTimestampPool.Get(entity).Set(currentTime);
                    break;
                }   
            }
            else
            {
                _lastSpawnTimestampPool.Add(_world.NewEntity()).Set(currentTime);
            }
        }

        private Vector3? FindValidSpawnPosition(Vector3 heroPosition)
        {
            const int MAX_ATTEMPTS = 50;
            const float MIN_DISTANCE = 1f;

            for (int i = 0; i < MAX_ATTEMPTS; i++)
            {
                Vector2 randomCircle = Random.insideUnitCircle * _spawnDistanceFromHero;
                Vector3 candidatePosition = new Vector3(
                    heroPosition.x + randomCircle.x,
                    heroPosition.y,
                    heroPosition.z + randomCircle.y
                );

                bool isValidPosition = true;
                foreach (var border in _bordersGeometryProvider.Borders)
                {
                    Vector3 closestPointOnBorder = border.ClosestPoint(candidatePosition);
                    float distanceToBorder = Vector3.Distance(candidatePosition, closestPointOnBorder);
                    
                    if (distanceToBorder < MIN_DISTANCE)
                    {
                        isValidPosition = false;
                        break;
                    }
                }

                if (isValidPosition)
                {
                    return candidatePosition;
                }
            }

            return null;
        }
    }
}
