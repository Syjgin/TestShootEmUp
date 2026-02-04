using SevenBoldPencil.EasyEvents;

namespace Events
{
    public struct PlayerShootEvent : IEventSingleton
    {
        public readonly int Strength;

        public PlayerShootEvent(int strength)
        {
            Strength = strength;
        }
    }
}