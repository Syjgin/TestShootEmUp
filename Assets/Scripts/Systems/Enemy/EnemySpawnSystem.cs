using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using Systems.Utils;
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
        private ObjectPool<EnemyUi> _enemyUiPool;
        private EcsPool<Components.Enemy> _enemyComponentPool;
        private EcsPool<LastEnemySpawnTimestamp> _lastSpawnTimestampPool;
        private EcsPool<GameState> _gameStatePool;
        private EcsPool<Hp> _hpPool;
        private EcsFilter _lastSpawnFilter;
        private EcsFilter _gameStateFilter;
        private EcsFilter _heroFilter;
        private PlayerInput _playerInput;

        private float _spawnInterval;
        private int _initialHp;
        private const float SpawnMargin = 2f;
        private EcsWorld _world;
        private RaycastHit[] _raycastHits;

        // Кэшированные границы внутренней области
        private float _minX;
        private float _maxX;
        private float _minZ;
        private float _maxZ;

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
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY_UI, out _enemyUiPool);
            
            _spawnInterval = sharedData.EnemySettings.SpawnInterval;
            _initialHp = sharedData.EnemySettings.MaxHealth;
            _playerInput = sharedData.PlayerInput;

            var world = systems.GetWorld();
            _enemyComponentPool = world.GetPool<Components.Enemy>();
            _lastSpawnTimestampPool = world.GetPool<LastEnemySpawnTimestamp>();
            _gameStatePool = world.GetPool<GameState>();
            _hpPool = world.GetPool<Hp>();
            _lastSpawnFilter = world.Filter<LastEnemySpawnTimestamp>().End();
            _gameStateFilter = world.Filter<GameState>().End();
            _heroFilter = world.Filter<Components.Hero>().End();
            _raycastHits = new RaycastHit[1];

            CalculateLevelBounds();
        }

        private void CalculateLevelBounds()
        {
            if (_bordersGeometryProvider == null || _bordersGeometryProvider.Borders == null || _bordersGeometryProvider.Borders.Length == 0)
                return;

            _minX = float.MaxValue;
            _maxX = float.MinValue;
            _minZ = float.MaxValue;
            _maxZ = float.MinValue;

            foreach (var border in _bordersGeometryProvider.Borders)
            {
                if (border == null) continue;
                var closestToZero = border.ClosestPoint(Vector3.zero);
                if(closestToZero.x < _minX)
                    _minX = closestToZero.x;
                if (closestToZero.x > _maxX)
                    _maxX = closestToZero.x;
                if(closestToZero.z < _minZ)
                    _minZ = closestToZero.z;
                if (closestToZero.z > _maxZ)
                    _maxZ = closestToZero.z;
            }
        }

        private bool IsInsideLevelBounds(Vector3 position)
        {
            return position.x >= _minX && position.x <= _maxX 
                && position.z >= _minZ && position.z <= _maxZ;
        }

        public void Run(IEcsSystems systems)
        {
            if (!GameUtils.IsGameRunning(_gameStateFilter, _gameStatePool))
                return;

            var currentTime = Time.timeSinceLevelLoad;
            var lastSpawnTime = 0f;
            var hasLastSpawn = false;

            foreach (var entity in _lastSpawnFilter)
            {
                ref var timestamp = ref _lastSpawnTimestampPool.Get(entity);
                lastSpawnTime = timestamp.Timestamp;
                hasLastSpawn = true;
                break;
            }

            if (hasLastSpawn && currentTime - lastSpawnTime < _spawnInterval)
                return;

            var heroPosition = Vector3.zero;
            var foundHero = false;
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
            _hpPool.Add(enemyEntity).Init(_initialHp);
            var enemyUi = _enemyUiPool.CreateObject(enemyEntity);
            enemyUi.HpText.text = _initialHp.ToString();
            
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
            
            float maxVisibleDistance = CalculateMaxVisibleDistance();
            float spawnDistance = maxVisibleDistance + SpawnMargin;

            Vector3 cameraPosition = _playerInput.camera.transform.position;

            for (int i = 0; i < maxAttempts; i++)
            {
                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                Vector3 candidatePosition = new Vector3(
                    cameraPosition.x + randomDirection.x * spawnDistance,
                    heroPosition.y,
                    cameraPosition.z + randomDirection.y * spawnDistance
                );

                if (IsInsideLevelBounds(candidatePosition))
                {
                    return candidatePosition;
                }
            }

            return null;
        }

        private float CalculateMaxVisibleDistance()
        {
            Vector2[] viewportCorners =
            {
                new(0, 0),
                new(0, 1),
                new(1, 0),
                new(1, 1)
            };

            float maxDistance = 0f;
            var camera = _playerInput.camera;
            Vector3 cameraPosition = camera.transform.position;

            foreach (var corner in viewportCorners)
            {
                Ray ray = camera.ViewportPointToRay(new Vector3(corner.x, corner.y, 0));

                Physics.RaycastNonAlloc(ray, _raycastHits, Mathf.Infinity);
                float distance = Vector3.Distance(cameraPosition, _raycastHits[0].point);
                maxDistance = Mathf.Max(maxDistance, distance);
            }

            if (maxDistance <= 0f)
            {
                maxDistance = camera.farClipPlane;
            }

            return maxDistance;
        }
    }
}