using System;
using SevenBoldPencil.EasyEvents;

namespace Events
{
    public struct PlayerMoveEvent : IEventSingleton
    {
        [Flags]
        public enum Direction
        {
            None = 0,
            Left = 1,
            Right = 2,
            Up = 4,
            Down = 8,
        }

        public readonly Direction MoveDirection;
        
        public PlayerMoveEvent (Direction moveDirection)
        {
            MoveDirection = moveDirection;
        }
    }
}