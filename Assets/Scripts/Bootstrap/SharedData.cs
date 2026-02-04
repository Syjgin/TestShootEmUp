using Configs;
using Pools;
using SevenBoldPencil.EasyEvents;
using UnityEngine;
using UnityEngine.InputSystem;
using Views;

namespace Bootstrap
{
    public class SharedData
    {
        public readonly EventsBus EventsBus;
        public readonly HeroSettings HeroSettings;
        public readonly EnemySettings EnemySettings;
        public readonly PoolSet PoolSet;
        public readonly PlayerInput PlayerInput;
        public readonly BordersGeometryProvider BordersGeometryProvider;

        public SharedData(HeroSettings heroSettings, EnemySettings enemySettings, PoolSet poolSet,
            EventsBus eventsBus, PlayerInput playerInput, BordersGeometryProvider bordersGeometryProvider)
        {
            HeroSettings = heroSettings;
            EnemySettings = enemySettings;
            PoolSet = poolSet;
            EventsBus = eventsBus;
            PlayerInput = playerInput;
            BordersGeometryProvider = bordersGeometryProvider;
        }
    }
}