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
        private MainUi _hpUi;
        private EcsPool<Hp> _hpPool;
        private EcsFilter _heroFilter;
        private EcsPool<HpDirty> _hpDirtyPool;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.MAIN_UI, out ObjectPool<MainUi> heroUiPool);
            _hpUi = heroUiPool.CreateObject();
            
            var world = systems.GetWorld();
            _hpPool = world.GetPool<Hp>();
            _hpDirtyPool = world.GetPool<HpDirty>();
            _heroFilter = world.Filter<Hp>().Inc<Components.Hero>().Inc<HpDirty>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _heroFilter)
            {
                ref var hp = ref _hpPool.Get(entity);
                _hpUi.HpText.text = hp.Value.ToString();
                _hpDirtyPool.Del(entity);
                break;
            }
        }
    }
}
