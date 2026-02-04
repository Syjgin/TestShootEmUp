using Bootstrap;
using Components;
using Events;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Systems
{
    public class PlayerInputSystem : IEcsInitSystem, IEcsDestroySystem, IEcsRunSystem
    {
        private PlayerInput _playerInput;
        private EventsBus _eventsBus;
        private InputAction _moveAction;
        private EcsPool<GameState> _gameStatePool;
        private EcsFilter _gameStateFilter;
        private PlayerMoveEvent.Direction _direction;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _playerInput = sharedData.PlayerInput;
            _eventsBus = sharedData.EventsBus;

            _moveAction = _playerInput.actions["Move"];
            
            var world = systems.GetWorld();
            _gameStatePool = world.GetPool<GameState>();
            _gameStateFilter = world.Filter<GameState>().End();
            
            _moveAction.performed += OnMovePerformed;
            _moveAction.canceled += OnMoveCanceled;
        }

        public void Destroy(IEcsSystems systems)
        {
            if (_moveAction == null) 
                return;
            _moveAction.performed -= OnMovePerformed;
            _moveAction.canceled -= OnMoveCanceled;
        }

        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            var input = context.ReadValue<Vector2>();
            _direction = ParseDirection(input);
        }

        private void OnMoveCanceled(InputAction.CallbackContext context)
        {
            _direction = PlayerMoveEvent.Direction.None;
        }

        private PlayerMoveEvent.Direction ParseDirection(Vector2 input)
        {
            var result = PlayerMoveEvent.Direction.None;

            if (input.x < 0)
                result |= PlayerMoveEvent.Direction.Left;
            else if (input.x > 0)
                result |= PlayerMoveEvent.Direction.Right;

            if (input.y > 0)
                result |= PlayerMoveEvent.Direction.Up;
            else if (input.y < 0)
                result |= PlayerMoveEvent.Direction.Down;

            return result;
        }

        public void Run(IEcsSystems systems)
        {
            if(_direction == PlayerMoveEvent.Direction.None)
                return;
            foreach (var entity in _gameStateFilter)
            {
                ref var gameState = ref _gameStatePool.Get(entity);
                if (!gameState.IsRunning)
                    return;
            }
            _eventsBus.NewEventSingleton<PlayerMoveEvent>() = new PlayerMoveEvent(_direction);
        }
    }
}
