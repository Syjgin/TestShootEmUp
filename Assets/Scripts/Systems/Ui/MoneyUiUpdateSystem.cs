using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using Views;

namespace Systems.Ui
{
    public class MoneyUiUpdateSystem : IEcsInitSystem, IEcsRunSystem
    {
        private MainUi _moneyUi;
        private EcsPool<HeroMoney> _moneyPool;
        private EcsFilter _heroFilter;
        private EcsPool<MoneyUiDirty> _moneyDirtyPool;
        private const string MONEY_FORMAT = "Money: {0}";

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            if (sharedData.PoolSet.TryGetPool(PrefabConsts.MAIN_UI, out ObjectPool<MainUi> mainUiPool))
            {
                mainUiPool.TryGetObjectByEntity(-1, out _moneyUi);
            }
            
            var world = systems.GetWorld();
            _moneyPool = world.GetPool<HeroMoney>();
            _moneyDirtyPool = world.GetPool<MoneyUiDirty>();
            _heroFilter = world.Filter<HeroMoney>().Inc<Components.Hero>().Inc<MoneyUiDirty>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _heroFilter)
            {
                ref var money = ref _moneyPool.Get(entity);
                _moneyUi.ScoreText.text = string.Format(MONEY_FORMAT, money.Value);
                _moneyDirtyPool.Del(entity);
                break;
            }
        }
    }
}
