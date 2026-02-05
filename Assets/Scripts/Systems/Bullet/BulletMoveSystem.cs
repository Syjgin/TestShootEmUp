using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using Systems.Utils;
using UnityEngine;
using Views;

namespace Systems.Bullet
{
    public class BulletMoveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _bulletFilter;
        private ObjectPool<TriggerableObject> _bulletPool;
        private float _shootSpeed;
        private EcsFilter _gameStateFilter;
        private EcsPool<GameState> _gameStatePool;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.BULLET, out _bulletPool);
            _shootSpeed = sharedData.HeroSettings.ShootSpeed;
            
            var world = systems.GetWorld();
            _bulletFilter = world.Filter<Components.Bullet>().End();
            _gameStateFilter = world.Filter<GameState>().End();
            _gameStatePool = world.GetPool<GameState>();
        }

        public void Run(IEcsSystems systems)
        {
            if (!GameUtils.IsGameRunning(_gameStateFilter, _gameStatePool))
                return;
            foreach (var entity in _bulletFilter)
            {
                if (!_bulletPool.TryGetObjectByEntity(entity, out var bulletObject))
                    continue;

                var transform = bulletObject.transform;
                var moveDirection = transform.forward;
                var newPosition = transform.position + moveDirection * _shootSpeed * Time.fixedDeltaTime;
                bulletObject.Rigidbody.MovePosition(newPosition);
            }
        }
    }
}
