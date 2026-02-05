using Bootstrap;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using UnityEngine;
using Views;

namespace Systems.Hero
{
    public class HeroMoveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private EcsFilter _heroFilter;
        private ObjectPool<MovableObject> _heroPool;
        private float _movementSpeed;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            _movementSpeed = sharedData.HeroSettings.MovementSpeed;
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.HERO, out _heroPool);
            
            var world = systems.GetWorld();
            _heroFilter = world.Filter<Components.Hero>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_eventsBus.HasEventSingleton<PlayerMoveEvent>()) return;
            
            ref var moveEvent = ref _eventsBus.GetEventBodySingleton<PlayerMoveEvent>();
            
            foreach (var entity in _heroFilter)
            {
                if(!_heroPool.TryGetObjectByEntity(entity, out var heroObject)) 
                    continue;
                var rigidbody = heroObject.Rigidbody;
                
                var direction = GetDirectionVector(moveEvent.MoveDirection);
                
                if (direction != Vector3.zero)
                {
                    var targetPosition = rigidbody.position + direction * _movementSpeed * Time.fixedDeltaTime;
                    rigidbody.MovePosition(targetPosition);
                }
                
                break; 
            }
        }

        private Vector3 GetDirectionVector(PlayerMoveEvent.Direction direction)
        {
            var result = Vector3.zero;

            if ((direction & PlayerMoveEvent.Direction.Up) != 0)
                result += Vector3.forward;
            if ((direction & PlayerMoveEvent.Direction.Down) != 0)
                result += Vector3.back;
            if ((direction & PlayerMoveEvent.Direction.Left) != 0)
                result += Vector3.left;
            if ((direction & PlayerMoveEvent.Direction.Right) != 0)
                result += Vector3.right;

            return result.normalized;
        }
    }
}
