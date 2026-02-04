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
    public class HeroSpawnSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private ObjectPool<MovableObject> _heroPool;
        private EcsFilter _heroFilter;
        private EcsPool<Hero> _heroPoolComponent;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            var world = systems.GetWorld();
            _heroPoolComponent = world.GetPool<Hero>();
            _heroFilter = world.Filter<Hero>().End();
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
            _heroPool.GetObject(newEntity);
        }
    }
}
