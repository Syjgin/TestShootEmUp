using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using Views;

namespace Systems.Hero
{
    public class HeroHpUiUpdateSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private MainUi _mainUi;
        private EcsPool<Hp> _hpPool;
        private EcsFilter _heroFilter;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.MAIN_UI, out ObjectPool<MainUi> heroUiPool);
            _mainUi = heroUiPool.CreateObject();
            
            var world = systems.GetWorld();
            _hpPool = world.GetPool<Hp>();
            _heroFilter = world.Filter<Hp>().Inc<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<HeroHpChangedEvent>()) return;
            
            foreach (var entity in _heroFilter)
            {
                ref var hp = ref _hpPool.Get(entity);
                _mainUi.HpText.text = hp.Value.ToString();
                break;
            }
        }
    }
}
