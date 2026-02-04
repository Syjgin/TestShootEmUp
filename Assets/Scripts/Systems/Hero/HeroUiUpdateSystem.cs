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
    public class HeroUiUpdateSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private HeroUi _heroUi;
        private EcsPool<Hp> _hpPool;
        private EcsFilter _heroFilter;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO_UI, out ObjectPool<HeroUi> heroUiPool);
            _heroUi = heroUiPool.CreateObject(-1);
            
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
                _heroUi.HpText.text = hp.Value.ToString();
                break;
            }
        }
    }
}
