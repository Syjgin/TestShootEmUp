using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using Views;

namespace Systems.Enemy
{
    public class EnemyHpUiUpdateSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<EnemyUi> _enemyUiPool;
        private EcsPool<Hp> _hpPool;
        private EcsPool<HpUiDirty> _hpDirtyPool;
        private EcsFilter _enemyFilter;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY_UI, out _enemyUiPool);
            
            var world = systems.GetWorld();
            _hpPool = world.GetPool<Hp>();
            _hpDirtyPool = world.GetPool<HpUiDirty>();
            _enemyFilter = world.Filter<Hp>().Inc<Components.Enemy>().Inc<HpUiDirty>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _enemyFilter)
            {
                ref var hp = ref _hpPool.Get(entity);
                
                if (_enemyUiPool.TryGetObjectByEntity(entity, out var enemyUi))
                {
                    enemyUi.HpText.text = hp.Value.ToString();
                }
                
                _hpDirtyPool.Del(entity);
            }
        }
    }
}
