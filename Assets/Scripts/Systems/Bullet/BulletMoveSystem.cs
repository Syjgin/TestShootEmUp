using Bootstrap;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using Views;

namespace Systems.Bullet
{
    public class BulletMoveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _bulletFilter;
        private ObjectPool<TriggerableObject> _bulletPool;
        private float _shootSpeed;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.BULLET, out _bulletPool);
            _shootSpeed = sharedData.HeroSettings.ShootSpeed;
            
            var world = systems.GetWorld();
            _bulletFilter = world.Filter<Components.Bullet>().End();
        }

        public void Run(IEcsSystems systems)
        {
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
