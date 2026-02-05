using Bootstrap;
using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using UnityEngine;
using Views;

namespace Systems
{
    public class FirstLaunchSystem : IEcsInitSystem
    {
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var sharedData = systems.GetShared<SharedData>();
            if(sharedData.PoolSet.TryGetPool<BordersGeometryProvider>(PrefabConsts.LEVEL, out var levelPool))
            {
                levelPool.CreateObject();
            }

            if (sharedData.PoolSet.TryGetPool<Camera>(PrefabConsts.CAMERA, out var cameraPool))
            {
                var cameraObject = cameraPool.CreateObject();
                sharedData.PlayerInput.camera = cameraObject;
            }

            if (sharedData.PoolSet.TryGetPool(PrefabConsts.MAIN_UI, out ObjectPool<MainUi> mainUiPool))
            {
                mainUiPool.CreateObject();   
            }
            var gameStatePool = world.GetPool<GameState>();
            gameStatePool.Add(world.NewEntity()).SetRunning(true);
            var events = systems.GetShared<SharedData>().EventsBus;
            events.NewEventSingleton<RestartEvent>();
        }
    }
}