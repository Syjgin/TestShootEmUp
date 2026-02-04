using Configs;
using SevenBoldPencil.EasyEvents;

namespace Bootstrap
{
    public class SharedData
    {
        public readonly EventsBus EventsBus;
        public readonly PlayerSettings PlayerSettings;
        public readonly EnemySettings EnemySettings;
        
        public SharedData(PlayerSettings playerSettings, EnemySettings enemySettings, EventsBus eventsBus)
        {
            PlayerSettings = playerSettings;
            EnemySettings = enemySettings;
            EventsBus = eventsBus;
        }
    }
}