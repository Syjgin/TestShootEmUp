using Bootstrap;
using Components;
using Configs;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using UnityEngine.InputSystem;
using Views;

namespace Systems.Enemy
{
    public class EnemyHpUiPositionSystem : IEcsInitSystem, IEcsRunSystem
    {
        private ObjectPool<MovableObject> _enemyPool;
        private ObjectPool<EnemyUi> _enemyUiPool;
        private EcsFilter _enemyFilter;
        private PlayerInput _playerInput;
        private readonly Vector3 _screenOffset = new(0, 50, 0);

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY, out _enemyPool);
            sharedData.PoolSet.TryGetPool(PrefabConsts.ENEMY_UI, out _enemyUiPool);
            
            _playerInput = sharedData.PlayerInput;
            
            var world = systems.GetWorld();
            _enemyFilter = world.Filter<Components.Enemy>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if(_playerInput.camera == null)
                return;
            foreach (var entity in _enemyFilter)
            {
                if (!_enemyPool.TryGetObjectByEntity(entity, out var enemyObject))
                    continue;
                
                if (!_enemyUiPool.TryGetObjectByEntity(entity, out var enemyUi))
                    continue;
                
                var enemyPosition = enemyObject.transform.position;
                var screenPosition = _playerInput.camera.WorldToScreenPoint(enemyPosition);
                
                if (screenPosition.z > 0)
                {
                    enemyUi.gameObject.SetActive(true);
                    enemyUi.transform.position = screenPosition + _screenOffset;
                }
                else
                {
                    enemyUi.gameObject.SetActive(false);
                }
            }
        }
    }
}
