namespace Systems
{
    using Components;
    using Leopotam.EcsLite;

    namespace Utils
    {
        public static class GameUtils
        {
            public static bool IsGameRunning(EcsFilter gameStateFilter, EcsPool<GameState> gameStatePool)
            {
                if (gameStateFilter.GetEntitiesCount() == 0)
                    return false;

                foreach (var entity in gameStateFilter)
                {
                    ref var gameState = ref gameStatePool.Get(entity);
                    if (!gameState.IsRunning)
                        return false;
                }

                return true;
            }
        }
    }
}