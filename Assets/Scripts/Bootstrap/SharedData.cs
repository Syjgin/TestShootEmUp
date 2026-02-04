using Configs;
using Pools;
using SevenBoldPencil.EasyEvents;
using UnityEngine;
using Views;

namespace Bootstrap
{
    public class SharedData
    {
        public readonly EventsBus EventsBus;
        public readonly HeroSettings HeroSettings;
        public readonly EnemySettings EnemySettings;
        public readonly PoolSet PoolSet;

        public SharedData(HeroSettings heroSettings, EnemySettings enemySettings, PoolSet poolSet,
            EventsBus eventsBus)
        {
            HeroSettings = heroSettings;
            EnemySettings = enemySettings;
            PoolSet = poolSet;
            EventsBus = eventsBus;
        }
    }
}