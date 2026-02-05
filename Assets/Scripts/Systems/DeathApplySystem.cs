using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using UnityEngine;
using Views;

namespace Systems
{
    public class DeathApplySystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<MovableObject> _enemyPool;
        private ObjectPool<MovableObject> _heroPool;
        private ObjectPool<Camera> _cameraPool;
        private ObjectPool<EnemyUi> _enemyUiPool;
        private EcsPool<Components.Hero> _heroPoolComponent;
        private EcsPool<GameState> _gameStatePool;
        
        private EcsFilter _lastEnemySpawnTimestampFilter;
        
        private EcsFilter _gameStateFilter;
        private EcsFilter _deadFilter;
        private EcsFilter _allEnemiesFilter;
        private EventsBus _eventsBus;
        private EcsWorld _world;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();
            _eventsBus = sharedData.EventsBus;

            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY_UI, out _enemyUiPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.CAMERA, out _cameraPool);

            _heroPoolComponent = _world.GetPool<Components.Hero>();
            _gameStatePool = _world.GetPool<GameState>();

            _gameStateFilter = _world.Filter<GameState>().End();
            _deadFilter = _world.Filter<Dead>().End();
            _allEnemiesFilter = _world.Filter<Components.Enemy>().End();
            _lastEnemySpawnTimestampFilter = _world.Filter<LastEnemySpawnTimestamp>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _deadFilter)
            {
                if (_heroPoolComponent.Has(entity))
                {
                    foreach (var gameStateEntity in _gameStateFilter)
                    {
                        ref var gameState = ref _gameStatePool.Get(gameStateEntity);
                        gameState.SetRunning(false);
                        foreach (var lastEnemyTimestampEntity in _lastEnemySpawnTimestampFilter)
                        {
                            _world.DelEntity(lastEnemyTimestampEntity);
                            break;
                        }

                        foreach (var enemyEntity in _allEnemiesFilter)
                        {
                            _enemyPool.ReturnObject(enemyEntity);  
                            _enemyUiPool.ReturnObject(enemyEntity);
                            _world.DelEntity(enemyEntity);
                        }
                        break;
                    }

                    if (_cameraPool.TryGetObjectByEntity(-1, out var camera))
                    {
                        camera.transform.SetParent(camera.transform.parent.parent);
                    }
                    _heroPool.ReturnObject(entity);
                    _eventsBus.NewEventSingleton<GameOverEvent>() = new GameOverEvent();
                }
                else
                {
                    _enemyPool.ReturnObject(entity);  
                    _enemyUiPool.ReturnObject(entity);
                }

                _world.DelEntity(entity);
            }
        }
    }
}
