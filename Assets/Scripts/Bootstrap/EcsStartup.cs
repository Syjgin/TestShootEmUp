using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using Systems;
using UnityEngine;
using Views;

namespace Bootstrap
{
    sealed class EcsStartup : MonoBehaviour
    {
        [SerializeField] private HeroSettings heroSettings;
        [SerializeField] private EnemySettings _enemySettings;
        [SerializeField] private PrefabLocator _prefabLocator;
        private EcsWorld _world;
        private IEcsSystems _systems;

        void Start()
        {
            _prefabLocator.InitializeCache();
            _world = new EcsWorld();
            var eventsBus = new EventsBus();
            var heroPool = new ObjectPool<MovableObject>(_prefabLocator.GetPrefabById(PrefabConsts.HERO), 1);
            var enemyPool = new ObjectPool<MovableObject>(_prefabLocator.GetPrefabById(PrefabConsts.ENEMY));
            var moneyPool = new ObjectPool<TriggerableObject>(_prefabLocator.GetPrefabById(PrefabConsts.MONEY));
            var sharedData = new SharedData(heroSettings, _enemySettings, heroPool, enemyPool, moneyPool, eventsBus);
            _systems = new EcsSystems(_world, sharedData);
            _systems
                .Add(new FirstLaunchSystem())
                .Add(new HeroSpawnSystem())
                // register your systems here, for example:
                // .Add (new TestSystem1 ())
                // .Add (new TestSystem2 ())
                
#if UNITY_EDITOR
                .Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem())
#endif
                .Add(eventsBus.GetDestroyEventsSystem()
                    .IncSingleton<PlayerShootEvent>()
                    .IncSingleton<PlayerMoveEvent>()
                    .IncSingleton<GameOverEvent>()
                    .IncSingleton<RestartEvent>()
                )
                .Init();
        }

        void Update()
        {
            // process systems here.
            _systems?.Run();
        }

        void OnDestroy()
        {
            if (_systems != null)
            {
                // list of custom worlds will be cleared
                // during IEcsSystems.Destroy(). so, you
                // need to save it here if you need.
                _systems.Destroy();
                _systems = null;
            }

            // cleanup custom worlds here.

            // cleanup default world.
            if (_world != null)
            {
                _world.Destroy();
                _world = null;
            }
        }
    }
}