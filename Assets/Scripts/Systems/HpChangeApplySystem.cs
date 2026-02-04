using Bootstrap;
using Components;
using Events;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;

namespace Systems
{
    public class HpChangeApplySystem : IEcsInitSystem, IEcsRunSystem
    {
        private EventsBus _eventsBus;
        private EcsFilter _hpChangedFilter;
        private EcsPool<Hp> _hpPool;
        private EcsPool<Components.Hero> _heroPool;
        private EcsPool<HpChanged> _hpChangedPool;

        public void Init(IEcsSystems systems)
        {
            var sharedData = systems.GetShared<SharedData>();
            _eventsBus = sharedData.EventsBus;
            
            var world = systems.GetWorld();
            _hpChangedFilter = world.Filter<HpChanged>().End();
            _hpPool = world.GetPool<Hp>();
            _heroPool = world.GetPool<Components.Hero>();
            _hpChangedPool = world.GetPool<HpChanged>();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _hpChangedFilter)
            {
                var hpChanged = _hpChangedPool.Get(entity);
                var hp = _hpPool.Get(entity);
                hp.Change(hpChanged.Amount);
                
                var isHero = _heroPool.Has(entity);
                if (isHero)
                {
                    _eventsBus.NewEventSingleton<HeroHpChangedEvent>();
                    if(hp.IsDead)
                        _eventsBus.NewEventSingleton<GameOverEvent>();
                }
                
                _hpChangedPool.Del(entity);
            }
        }
    }
}