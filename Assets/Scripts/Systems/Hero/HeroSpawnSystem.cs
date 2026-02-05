using Bootstrap;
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
        private EcsPool<Components.Hero> _heroPoolComponent;
        private PlayerInput _playerInput;
        private Vector3 _initialPosition = new(0, 0.5f, 0);

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            _playerInput = sharedData.PlayerInput;
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.CAMERA, out _cameraPool);
            var world = systems.GetWorld();
            _heroPoolComponent = world.GetPool<Components.Hero>();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<RestartEvent>()) return;
            
            var newEntity = systems.GetWorld().NewEntity();
            _heroPoolComponent.Add(newEntity);
            var heroPrefab = _heroPool.CreateObject(newEntity);
            heroPrefab.transform.position = _initialPosition;
            if (_cameraPool.TryGetObjectByEntity(-1, out var camera))
            {
                var localPosition = camera.transform.localPosition;
                camera.transform.SetParent(heroPrefab.transform, false);
                camera.transform.localPosition = localPosition;
            }
        }
    }
}
