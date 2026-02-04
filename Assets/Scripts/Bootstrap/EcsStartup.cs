using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using Systems;
using Systems.Hero;
using UnityEngine;
using UnityEngine.InputSystem;
using Views;

namespace Bootstrap
{
    sealed class EcsStartup : MonoBehaviour
    {
        [SerializeField] private HeroSettings heroSettings;
        [SerializeField] private EnemySettings _enemySettings;
        [SerializeField] private PrefabLocator _prefabLocator;
        [SerializeField] private GameObject _uiRoot;
        [SerializeField] private PlayerInput _playerInput;
        
        private EcsWorld _world;
        private IEcsSystems _updateRunSystems;
        private IEcsSystems _fixedUpdateRunSystems;

        void Start()
        {
            _prefabLocator.InitializeCache();
            _world = new EcsWorld();
            var eventsBus = new EventsBus();
            
            var heroPool = new ObjectPool<MovableObject>(_prefabLocator.GetPrefabById(PrefabConsts.HERO), 1);
            var enemyPool = new ObjectPool<MovableObject>(_prefabLocator.GetPrefabById(PrefabConsts.ENEMY));
            var moneyPool = new ObjectPool<TriggerableObject>(_prefabLocator.GetPrefabById(PrefabConsts.MONEY));
            var heroUiPool = new ObjectPool<HeroUi>(_prefabLocator.GetPrefabById(PrefabConsts.HERO_UI), 1, _uiRoot.transform);
            var levelPool = new ObjectPool<BordersGeometryProvider>(_prefabLocator.GetPrefabById(PrefabConsts.LEVEL), 1);
            var poolSet = new PoolSet();
            poolSet.RegisterPool(PrefabConsts.HERO, heroPool);
            poolSet.RegisterPool(PrefabConsts.ENEMY, enemyPool);
            poolSet.RegisterPool(PrefabConsts.MONEY, moneyPool);
            poolSet.RegisterPool(PrefabConsts.HERO_UI, heroUiPool);
            poolSet.RegisterPool(PrefabConsts.LEVEL, levelPool);
            
            var sharedData = new SharedData(heroSettings, _enemySettings, poolSet, eventsBus, _playerInput);
            _updateRunSystems = new EcsSystems(_world, sharedData);
            _updateRunSystems
                .Add(new FirstLaunchSystem())
                .Add(new HeroSpawnSystem())
                .Add(new HeroInitHpSystem())
                .Add(new HpChangeApplySystem())
                .Add(new HeroUiUpdateSystem())
                .Add(new PlayerInputSystem())
                .Add(new HeroMoveSystem())
                .Add(new Systems.Enemy.EnemySpawnSystem())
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
                    .IncSingleton<HeroHpChangedEvent>()
                )
                .Init();
            
            _fixedUpdateRunSystems = new EcsSystems(_world);
            _fixedUpdateRunSystems.Init();
        }

        void Update()
        {
            _updateRunSystems?.Run();
        }

        void FixedUpdate()
        {
            _fixedUpdateRunSystems?.Run();
        }

        void OnDestroy()
        {
            if (_updateRunSystems != null)
            {
                _updateRunSystems.Destroy();
                _updateRunSystems = null;
            }

            if (_fixedUpdateRunSystems != null)
            {
                _fixedUpdateRunSystems.Destroy();
                _fixedUpdateRunSystems = null;
            }
            
            if (_world != null)
            {
                _world.Destroy();
                _world = null;
            }
        }
    }
}