using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using Views;

namespace Systems.Bullet
{
    public class BulletAddDamageSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<TriggerableObject> _bulletPool;
        private ObjectPool<MovableObject> _enemyPool;
        private EcsPool<HpChanged> _hpChangedPool;
        private EcsPool<Components.Bullet> _bulletComponentPool;
        private EcsPool<BulletCreated> _bulletCreatedPool;
        private EcsFilter _bulletCreatedFilter;
        private EcsWorld _world;
        private int _shootDamage;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _world = systems.GetWorld();

            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.BULLET, out _bulletPool);

            _shootDamage = sharedData.HeroSettings.ShootDamage;

            _hpChangedPool = _world.GetPool<HpChanged>();
            _bulletComponentPool = _world.GetPool<Components.Bullet>();

            _bulletCreatedFilter = _world.Filter<BulletCreated>().End();
            _bulletCreatedPool = _world.GetPool<BulletCreated>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _bulletCreatedFilter)
            {
                if (_bulletPool.TryGetObjectByEntity(entity, out var bulletPrefab))
                {
                    bulletPrefab.TriggeredEvent += OnBulletTriggered;
                }
                _bulletCreatedPool.Del(entity);
            }
        }

        private void OnBulletTriggered(TriggerableObject bulletObject, Collider otherCollider, bool isEnter)
        {
            if (!isEnter)
                return;
            var otherMovable = otherCollider.GetComponent<MovableObject>();
            if (otherMovable && _enemyPool.TryGetEntityByInstanceID(otherMovable.GetInstanceID(), out var enemyEntity))
            {
                _hpChangedPool.Add(enemyEntity).Init(-_shootDamage);
            }
            else
            {
                Debug.Log($"bullet collides with object {otherCollider.gameObject}");
            }
            
            if (_bulletPool.TryGetEntityByInstanceID(bulletObject.GetInstanceID(), out var bulletEntity))
            {
                bulletObject.Dispose();
                _bulletPool.ReturnObject(bulletEntity);
                _bulletComponentPool.Del(bulletEntity);
            }
        }
    }
}
