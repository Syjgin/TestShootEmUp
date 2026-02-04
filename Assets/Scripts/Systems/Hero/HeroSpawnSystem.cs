using Bootstrap;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using UnityEngine.InputSystem;
using Views;

namespace Systems.Hero
{
    public class HeroSpawnSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private ObjectPool<MovableObject> _heroPool;
        private EcsFilter _heroFilter;
        private EcsPool<Components.Hero> _heroPoolComponent;
        private PlayerInput _playerInput;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            _playerInput = sharedData.PlayerInput;
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            var world = systems.GetWorld();
            _heroPoolComponent = world.GetPool<Components.Hero>();
            _heroFilter = world.Filter<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<RestartEvent>()) return;

            foreach (var entity in _heroFilter)
            {
                _heroPool.ReturnObject(entity);
                _heroPoolComponent.Del(entity);
            }

            var newEntity = systems.GetWorld().NewEntity();
            _heroPoolComponent.Add(newEntity);
            var heroPrefab = _heroPool.CreateObject(newEntity);
            var cameraReference = heroPrefab.GetComponent<CameraReference>();
            _playerInput.camera = cameraReference.Camera;
        }
    }
}
