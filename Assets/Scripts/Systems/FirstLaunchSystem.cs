using Bootstrap;
using Events;
using Leopotam.EcsLite;

namespace Systems
{
    public class FirstLaunchSystem : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            var events = systems.GetShared<SharedData>().EventsBus;
            events.NewEventSingleton<RestartEvent>();
        }
    }
}