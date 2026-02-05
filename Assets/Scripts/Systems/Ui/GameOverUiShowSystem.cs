using Bootstrap;
using Configs;
using Events;
using Leopotam.EcsLite;
using Pools;
using SevenBoldPencil.EasyEvents;
using Views;

namespace Systems.Ui
{
    public class GameOverUiShowSystem : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
    {
        private MainUi _mainUi;
        private EventsBus _eventsBus;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            
            sharedData.PoolSet.TryGetPool(PrefabConsts.MAIN_UI, out ObjectPool<MainUi> mainUiPool);
            mainUiPool.TryGetObjectByEntity(-1, out _mainUi);
            
            _eventsBus = sharedData.EventsBus;
            
            _mainUi.RestartButton.onClick.AddListener(OnRestartButtonClick);
        }

        public void Run(IEcsSystems systems)
        {
            if (_eventsBus.HasEventSingleton<GameOverEvent>())
            {
                _mainUi.GameOverWindow.SetActive(true);
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            _mainUi.RestartButton.onClick.RemoveListener(OnRestartButtonClick);
        }

        private void OnRestartButtonClick()
        {
            _mainUi.GameOverWindow.SetActive(false);
            _eventsBus.NewEventSingleton<RestartEvent>();
        }
    }
}
