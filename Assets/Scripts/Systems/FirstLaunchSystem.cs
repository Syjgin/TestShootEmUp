using Bootstrap;
using Components;
using Events;
using Leopotam.EcsLite;

namespace Systems
{
    public class FirstLaunchSystem : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var gameStatePool = world.GetPool<GameState>();
            gameStatePool.Add(world.NewEntity()).SetRunning(true);
            var events = systems.GetShared<SharedData>().EventsBus;
            events.NewEventSingleton<RestartEvent>();
        }
    }
}