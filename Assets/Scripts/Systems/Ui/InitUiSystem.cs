using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;
using Views;

namespace Systems.Ui
{
    public class InitUiSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private HeroSettings _heroSettings;
        private EcsFilter _heroFilter;
        private EcsPool<Hp> _hpPool;
        private EcsPool<HeroMoney> _moneyPool;
        private EcsPool<HpUiDirty> _dirtyHpPool;
        private EcsPool<MoneyUiDirty> _dirtyMoneyPool;
        private MainUi _hpUi;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            _heroSettings = sharedData.HeroSettings;
            
            var world = systems.GetWorld();
            _hpPool = world.GetPool<Hp>();
            _dirtyHpPool = world.GetPool<HpUiDirty>();
            _moneyPool = world.GetPool<HeroMoney>();
            _dirtyMoneyPool = world.GetPool<MoneyUiDirty>();
            _heroFilter = world.Filter<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<RestartEvent>()) return;

            foreach (var entity in _heroFilter)
            {
                _hpPool.Add(entity).Init(_heroSettings.MaxHealth);
                _dirtyHpPool.Add(entity);
                _moneyPool.Add(entity).Init(0);
                _dirtyMoneyPool.Add(entity);
            }
        }
    }
}