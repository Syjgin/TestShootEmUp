using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Views;

namespace Systems
{
    public class FirstLaunchSystem : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            if(systems.GetShared<SharedData>().PoolSet.TryGetPool<BordersGeometryProvider>(PrefabConsts.LEVEL, out var level))
            {
                level.CreateObject(-1);
            }
            var gameStatePool = world.GetPool<GameState>();
            gameStatePool.Add(world.NewEntity()).SetRunning(true);
            var events = systems.GetShared<SharedData>().EventsBus;
            events.NewEventSingleton<RestartEvent>();
        }
    }
}