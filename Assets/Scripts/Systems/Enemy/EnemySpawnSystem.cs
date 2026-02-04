using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using UnityEngine.InputSystem;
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
        private PlayerInput _playerInput;

        private float _spawnInterval;
        private const float SpawnMargin = 2f;
        private EcsWorld _world;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();
            if (sharedData.PoolSet.TryGetPool<BordersGeometryProvider>(PrefabConsts.LEVEL, out var levelPool))
            {
                levelPool.TryGetObjectByEntity(-1, out _bordersGeometryProvider);   
            }

            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPrefabPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);

            _spawnInterval = sharedData.EnemySettings.SpawnInterval;
            _playerInput = sharedData.PlayerInput;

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
            const int maxAttempts = 50;
            const float minDistance = 1f;

            var camera = _playerInput.camera;
            if (camera == null)
                return null;

            var groundCollider = _bordersGeometryProvider.GroundCollider;
            if (groundCollider == null)
                return null;

            float maxVisibleDistance = CalculateMaxVisibleDistance(camera, groundCollider);
            float spawnDistance = maxVisibleDistance + SpawnMargin;

            Vector3 cameraPosition = camera.transform.position;

            for (int i = 0; i < maxAttempts; i++)
            {
                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                Vector3 candidatePosition = new Vector3(
                    cameraPosition.x + randomDirection.x * spawnDistance,
                    heroPosition.y,
                    cameraPosition.z + randomDirection.y * spawnDistance
                );

                bool isValidPosition = true;
                foreach (var border in _bordersGeometryProvider.Borders)
                {
                    Vector3 closestPointOnBorder = border.ClosestPoint(candidatePosition);
                    float distanceToBorder = Vector3.Distance(candidatePosition, closestPointOnBorder);

                    if (distanceToBorder < minDistance)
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

        private float CalculateMaxVisibleDistance(Camera camera, Collider groundCollider)
        {
            Vector2[] viewportCorners =
            {
                new(0, 0),
                new(0, 1),
                new(1, 0),
                new(1, 1)
            };

            float maxDistance = 0f;
            Vector3 cameraPosition = camera.transform.position;

            foreach (var corner in viewportCorners)
            {
                Ray ray = camera.ViewportPointToRay(new Vector3(corner.x, corner.y, 0));

                if (groundCollider.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
                {
                    float distance = Vector3.Distance(cameraPosition, hit.point);
                    maxDistance = Mathf.Max(maxDistance, distance);
                }
            }

            if (maxDistance <= 0f)
            {
                maxDistance = camera.farClipPlane;
            }

            return maxDistance;
        }
    }
}