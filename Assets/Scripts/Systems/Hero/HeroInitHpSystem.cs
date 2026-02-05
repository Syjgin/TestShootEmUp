using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;
using Views;

namespace Systems.Hero
{
    public class HeroInitHpSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private HeroSettings _heroSettings;
        private EcsFilter _heroFilter;
        private EcsPool<Hp> _hpPool;
        private EcsPool<HpUiDirty> _hpDirtyPool;
        private MainUi _hpUi;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            _heroSettings = sharedData.HeroSettings;
            
            var world = systems.GetWorld();
            _hpPool = world.GetPool<Hp>();
            _hpDirtyPool = world.GetPool<HpUiDirty>();
            _heroFilter = world.Filter<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<RestartEvent>()) return;

            foreach (var entity in _heroFilter)
            {
                _hpPool.Add(entity).Init(_heroSettings.MaxHealth);
                _hpDirtyPool.Add(entity);
            }
        }
    }
}