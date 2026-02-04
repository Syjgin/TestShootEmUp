using SevenBoldPencil.EasyEvents;

namespace Events
{
    public struct PlayerMoveEvent : IEventSingleton
    {
        public enum Direction
        {
            Left,
            Right,
            Up,
            Down,
        }

        public readonly Direction Value;
        
        public PlayerMoveEvent (Direction value)
        {
            Value = value;
        }
    }
}