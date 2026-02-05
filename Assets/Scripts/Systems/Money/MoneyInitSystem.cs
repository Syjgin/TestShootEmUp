using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using Views;

namespace Systems.Money
{
    public class MoneyInitSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<TriggerableObject> _moneyPool;
        private ObjectPool<MovableObject> _heroPool;
        private EcsPool<HeroMoney> _heroMoneyPool;
        private EcsPool<Components.Money> _moneyComponentPool;
        private EcsPool<MoneyCreated> _moneyCreatedPool;
        private EcsPool<MoneyUiDirty> _moneyUiDirtyPool;
        private EcsFilter _moneyCreatedFilter;
        private EcsWorld _world;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();

            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.MONEY, out _moneyPool);

            _heroMoneyPool = _world.GetPool<HeroMoney>();
            _moneyComponentPool = _world.GetPool<Components.Money>();
            _moneyCreatedPool = _world.GetPool<MoneyCreated>();
            _moneyUiDirtyPool = _world.GetPool<MoneyUiDirty>();

            _moneyCreatedFilter = _world.Filter<MoneyCreated>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _moneyCreatedFilter)
            {
                if (_moneyPool.TryGetObjectByEntity(entity, out var moneyPrefab))
                {
                    moneyPrefab.TriggeredEvent += OnMoneyTriggered;
                }
                _moneyCreatedPool.Del(entity);
            }
        }

        private void OnMoneyTriggered(TriggerableObject moneyObject, Collider otherCollider, bool isEnter)
        {
            if (!isEnter)
                return;

            var otherMovable = otherCollider.GetComponent<MovableObject>();
            if (otherMovable && _heroPool.TryGetEntityByInstanceID(otherMovable.GetInstanceID(), out var heroEntity))
            {
                ref var heroMoney = ref _heroMoneyPool.Get(heroEntity);
                heroMoney.Change(1);
                
                _moneyUiDirtyPool.Add(heroEntity);
                
                if (_moneyPool.TryGetEntityByInstanceID(moneyObject.GetInstanceID(), out var moneyEntity))
                {
                    moneyObject.TriggeredEvent -= OnMoneyTriggered;
                    _moneyPool.ReturnObject(moneyEntity);
                    _moneyComponentPool.Del(moneyEntity);
                }
            }
        }
    }
}
