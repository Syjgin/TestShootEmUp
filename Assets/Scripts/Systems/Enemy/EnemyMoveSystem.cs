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
    public class EnemyMoveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<MovableObject> _enemyPool;
        private ObjectPool<MovableObject> _heroPool;
        private EcsPool<EnemyAttacking> _enemyAttackingPool;
        private EcsPool<GameState> _gameStatePool;
        private EcsFilter _enemyFilter;
        private EcsFilter _heroFilter;
        private EcsFilter _gameStateFilter;
        private float _speed;
        private float _damageDistance;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            var world = systems.GetWorld();

            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);

            _speed = sharedData.EnemySettings.Speed;
            _damageDistance = sharedData.EnemySettings.DamageDistance;

            _enemyAttackingPool = world.GetPool<EnemyAttacking>();
            _gameStatePool = world.GetPool<GameState>();

            _enemyFilter = world.Filter<Components.Enemy>().Exc<Dead>().Exc<EnemyAttacking>().End();
            _heroFilter = world.Filter<Components.Hero>().End();
            _gameStateFilter = world.Filter<GameState>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!GameUtils.IsGameRunning(_gameStateFilter, _gameStatePool))
                return;

            MovableObject heroObject = null;
            foreach (var heroEntity in _heroFilter)
            {
                if (_heroPool.TryGetObjectByEntity(heroEntity, out heroObject))
                    break;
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

                if (distanceToHero <= _damageDistance)
                {
                    _enemyAttackingPool.Add(enemyEntity);
                    continue;
                }

                var moveDirection = (heroPosition - enemyPosition).normalized;
                var newPosition = enemyPosition + moveDirection * _speed * Time.fixedDeltaTime;
                enemyObject.Rigidbody.MovePosition(newPosition);
            }
        }
    }
}
