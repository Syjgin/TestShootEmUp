using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using Systems.Utils;
using UnityEngine;
using Views;

namespace Systems.Enemy
{
    public class EnemyAttackSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<MovableObject> _enemyPool;
        private ObjectPool<MovableObject> _heroPool;
        private EcsPool<Attacking> _attackingPool;
        private EcsPool<LastAttackTimestamp> _lastAttackTimestampPool;
        private EcsPool<HpChanged> _hpChangedPool;
        private EcsPool<GameState> _gameStatePool;
        private EcsFilter _enemyFilter;
        private EcsFilter _heroFilter;
        private EcsFilter _gameStateFilter;
        private float _damageDistance;
        private float _damageInterval;
        private int _damage;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            var world = systems.GetWorld();

            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);

            _damageDistance = sharedData.EnemySettings.DamageDistance;
            _damageInterval = sharedData.EnemySettings.DamageInterval;
            _damage = sharedData.EnemySettings.Damage;

            _attackingPool = world.GetPool<Attacking>();
            _lastAttackTimestampPool = world.GetPool<LastAttackTimestamp>();
            _hpChangedPool = world.GetPool<HpChanged>();
            _gameStatePool = world.GetPool<GameState>();

            _enemyFilter = world.Filter<Components.Enemy>().Inc<Attacking>().End();
            _heroFilter = world.Filter<Components.Hero>().Exc<Dead>().End();
            _gameStateFilter = world.Filter<GameState>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!GameUtils.IsGameRunning(_gameStateFilter, _gameStatePool))
                return;

            MovableObject heroObject = null;
            int heroEntity = -1;
            foreach (var entity in _heroFilter)
            {
                if (_heroPool.TryGetObjectByEntity(entity, out heroObject))
                {
                    heroEntity = entity;
                    break;
                }
            }

            if (heroObject == null)
                return;

            var heroPosition = heroObject.transform.position;

            foreach (var enemyEntity in _enemyFilter)
            {
                if (!_enemyPool.TryGetObjectByEntity(enemyEntity, out var enemyObject))
                    continue;

                var enemyPosition = enemyObject.transform.position;
                var distanceToHero = Vector3.Distance(enemyPosition, heroPosition);

                if (distanceToHero > _damageDistance)
                {
                    _attackingPool.Del(enemyEntity);
                    continue;
                }

                if (!_lastAttackTimestampPool.Has(enemyEntity))
                {
                    _lastAttackTimestampPool.Add(enemyEntity).Set(Time.timeSinceLevelLoad);
                    if(!_hpChangedPool.Has(heroEntity))
                        _hpChangedPool.Add(heroEntity).Init(-_damage);
                    continue;
                }

                ref var lastAttack = ref _lastAttackTimestampPool.Get(enemyEntity);
                if (Time.timeSinceLevelLoad - lastAttack.Timestamp > _damageInterval)
                {
                    if(!_hpChangedPool.Has(heroEntity))
                        _hpChangedPool.Add(heroEntity).Init(-_damage);
                    lastAttack.Set(Time.timeSinceLevelLoad);
                }
            }
        }
    }
}
