using Configs;
using Events;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;
using UnityEngine;

namespace Bootstrap
{
    sealed class EcsStartup : MonoBehaviour
    {
        [SerializeField] private PlayerSettings _playerSettings;
        [SerializeField] private EnemySettings _enemySettings;
        private EcsWorld _world;
        private IEcsSystems _systems;

        void Start()
        {
            _world = new EcsWorld();
            var eventsBus = new EventsBus();
            var sharedData = new SharedData(_playerSettings, _enemySettings, eventsBus);
            _systems = new EcsSystems(_world, sharedData);
            _systems
                // register your systems here, for example:
                // .Add (new TestSystem1 ())
                // .Add (new TestSystem2 ())
                
#if UNITY_EDITOR
                // add debug systems for custom worlds here, for example:
                // .Add (new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem ("events"))
                .Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem())
#endif
                .Add(eventsBus.GetDestroyEventsSystem()
                    .IncSingleton<PlayerShootEvent>()
                    .IncSingleton<PlayerMoveEvent>()
                    .IncSingleton<GameOverEvent>()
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