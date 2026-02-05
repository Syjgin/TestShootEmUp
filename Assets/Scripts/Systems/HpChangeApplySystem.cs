using Components;
using Leopotam.EcsLite;
using UnityEngine;

namespace Systems
{
    public class HpChangeApplySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _hpChangedFilter;
        private EcsPool<Hp> _hpPool;
        private EcsPool<Dead> _deadPool;
        private EcsPool<HpChanged> _hpChangedPool;
        private EcsPool<HpUiDirty> _hpDirtyPool;

        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            _hpChangedFilter = world.Filter<HpChanged>().End();
            _hpPool = world.GetPool<Hp>();
            _hpChangedPool = world.GetPool<HpChanged>();
            _hpDirtyPool = world.GetPool<HpUiDirty>();
            _deadPool = world.GetPool<Dead>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _hpChangedFilter)
            {
                ref var hpChanged = ref _hpChangedPool.Get(entity);
                ref var hp = ref _hpPool.Get(entity);
                hp.Change(hpChanged.Amount);
                _hpDirtyPool.Add(entity);
                if (hp.IsDead)
                {
                    _deadPool.Add(entity);
                }
                _hpChangedPool.Del(entity);
            }
        }
    }
}