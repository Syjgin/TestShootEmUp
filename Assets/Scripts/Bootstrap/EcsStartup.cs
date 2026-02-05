using Components;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using Systems;
using Systems.Bullet;
using Systems.Enemy;
using Systems.Hero;
using Systems.Money;
using Systems.Ui;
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
            
            var poolSet = CreatePrefabPoolSet();

            var sharedData = new SharedData(heroSettings, _enemySettings, poolSet, eventsBus, _playerInput);
            _updateRunSystems = new EcsSystems(_world, sharedData);
            _updateRunSystems
                .Add(new FirstLaunchSystem())
                .Add(new HeroSpawnSystem())
                .Add(new InitUiSystem())
                .Add(new BulletAddDamageSystem())
                .Add(new HpChangeApplySystem())
                .Add(new MoneySpawnSystem())
                .Add(new MoneyInitSystem())
                .Add(new HpUiUpdateSystem())
                .Add(new MoneyUiUpdateSystem())
                .Add(new EnemyHpUiUpdateSystem())
                .Add(new EnemyHpUiPositionSystem())
                .Add(new DeathApplySystem())
                .Add(new GameOverUiShowSystem())
                // register your systems here, for example:
                // .Add (new TestSystem1 ())
                // .Add (new TestSystem2 ())
                
#if UNITY_EDITOR
                .Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem())
#endif
                .Add(eventsBus.GetDestroyEventsSystem()
                    .IncSingleton<GameOverEvent>()
                    .IncSingleton<RestartEvent>()
                )
                .Init();
            
            _fixedUpdateRunSystems = new EcsSystems(_world, sharedData);
            _fixedUpdateRunSystems
                .Add(new PlayerInputSystem())
                .Add(new BulletSpawnSystem())
                .Add(new EnemySpawnSystem())
                .Add(new HeroMoveSystem())
                .Add(new BulletMoveSystem())
                .Add(new EnemyMoveSystem())
                .Add(new EnemyAttackSystem())
                .Add(eventsBus.GetDestroyEventsSystem()
                    .IncSingleton<PlayerMoveEvent>()
                )
                .Init();
        }

        private PoolSet CreatePrefabPoolSet()
        {
            var poolSet = new PoolSet();
            var heroPool = new ObjectPool<MovableObject>(_prefabLocator.GetPrefabById(PrefabConsts.HERO), 1);
            var enemyPool = new ObjectPool<MovableObject>(_prefabLocator.GetPrefabById(PrefabConsts.ENEMY));
            var moneyPool = new ObjectPool<TriggerableObject>(_prefabLocator.GetPrefabById(PrefabConsts.MONEY));
            var uiPool = new ObjectPool<MainUi>(_prefabLocator.GetPrefabById(PrefabConsts.MAIN_UI), 1, _uiRoot.transform);
            var levelPool = new ObjectPool<BordersGeometryProvider>(_prefabLocator.GetPrefabById(PrefabConsts.LEVEL), 1);
            var enemyUiPool = new ObjectPool<EnemyUi>(_prefabLocator.GetPrefabById(PrefabConsts.ENEMY_UI), parent: _uiRoot.transform);
            var bulletPool = new ObjectPool<TriggerableObject>(_prefabLocator.GetPrefabById(PrefabConsts.BULLET));
            var cameraPool = new ObjectPool<Camera>(_prefabLocator.GetPrefabById(PrefabConsts.CAMERA));
            
            poolSet.RegisterPool(PrefabConsts.HERO, heroPool);
            poolSet.RegisterPool(PrefabConsts.ENEMY, enemyPool);
            poolSet.RegisterPool(PrefabConsts.MONEY, moneyPool);
            poolSet.RegisterPool(PrefabConsts.MAIN_UI, uiPool);
            poolSet.RegisterPool(PrefabConsts.LEVEL, levelPool);
            poolSet.RegisterPool(PrefabConsts.ENEMY_UI, enemyUiPool);
            poolSet.RegisterPool(PrefabConsts.BULLET, bulletPool);
            poolSet.RegisterPool(PrefabConsts.CAMERA, cameraPool);
            return poolSet;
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