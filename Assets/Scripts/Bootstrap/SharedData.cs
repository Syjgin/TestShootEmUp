using Configs;
using Pools;
using SevenBoldPencil.EasyEvents;
using Views;

namespace Bootstrap
{
    public class SharedData
    {
        public readonly EventsBus EventsBus;
        public readonly HeroSettings HeroSettings;
        public readonly EnemySettings EnemySettings;
        public readonly ObjectPool<MovableObject> HeroPool;
        public readonly ObjectPool<MovableObject> EnemyPool;
        public readonly ObjectPool<TriggerableObject> MoneyPool;

        public SharedData(HeroSettings heroSettings, EnemySettings enemySettings, ObjectPool<MovableObject> heroPool,
            ObjectPool<MovableObject> enemyPool, ObjectPool<TriggerableObject> moneyPool,
            EventsBus eventsBus)
        {
            HeroSettings = heroSettings;
            EnemySettings = enemySettings;
            HeroPool = heroPool;
            EnemyPool = enemyPool;
            MoneyPool = moneyPool;
            EventsBus = eventsBus;
        }
    }
}