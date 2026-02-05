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
        private EcsPool<HpUiDirty> _hpDirtyPool;
        private const string HP_FORMAT = "HP: {0}";

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.MAIN_UI, out ObjectPool<MainUi> heroUiPool);
            _hpUi = heroUiPool.CreateObject();
            
            var world = systems.GetWorld();
            _hpPool = world.GetPool<Hp>();
            _hpDirtyPool = world.GetPool<HpUiDirty>();
            _heroFilter = world.Filter<Hp>().Inc<Components.Hero>().Inc<HpUiDirty>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _heroFilter)
            {
                ref var hp = ref _hpPool.Get(entity);
                _hpUi.HpText.text = string.Format(HP_FORMAT, hp.Value);
                _hpDirtyPool.Del(entity);
                break;
            }
        }
    }
}
