using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using UnityEngine;
using UnityEngine.InputSystem;
using Views;

namespace Systems.Hero
{
    public class HeroSpawnSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private ObjectPool<MovableObject> _heroPool;
        private ObjectPool<Camera> _cameraPool;
        private EcsWorld _world;
        private EcsPool<Components.Hero> _heroPoolComponent;
        private EcsPool<InitialPosition> _initialPositionPool;
        private EcsPool<GameState> _gameStatePool;
        private EcsFilter _gameStateFilter;
        private EcsFilter _initialPositionFilter;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.CAMERA, out _cameraPool);
            _world = systems.GetWorld();
            _heroPoolComponent = _world.GetPool<Components.Hero>();
            _initialPositionPool = _world.GetPool<InitialPosition>();
            _initialPositionFilter = _world.Filter<InitialPosition>().End();
            _gameStatePool = _world.GetPool<GameState>();
            _gameStateFilter = _world.Filter<GameState>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<RestartEvent>()) 
                return;
            
            var newEntity = systems.GetWorld().NewEntity();
            _heroPoolComponent.Add(newEntity);
            var heroPrefab = _heroPool.CreateObject(newEntity);
            if (!_cameraPool.TryGetObjectByEntity(-1, out var camera)) 
                return;
            if (_initialPositionFilter.GetEntitiesCount() > 0)
            {
                foreach (var entity in _initialPositionFilter)
                {
                    ref var initialPosition = ref _initialPositionPool.Get(entity);
                    camera.transform.position = initialPosition.CameraPosition;
                    heroPrefab.transform.position = initialPosition.HeroPosition;
                    break;
                }

                foreach (var entity in _gameStateFilter)
                {
                    ref var gameState = ref _gameStatePool.Get(entity);
                    gameState.SetRunning(true);
                    break;
                }
            }
            else
            {
                _initialPositionPool.Add(_world.NewEntity()).SetCameraAndHeroPosition(camera.transform.position, heroPrefab.transform.position);
            }
            camera.transform.SetParent(heroPrefab.transform);
        }
    }
}
