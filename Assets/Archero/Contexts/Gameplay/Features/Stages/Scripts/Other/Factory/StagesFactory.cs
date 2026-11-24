using System;
using Gameplay.Features.AI.Enemy;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Stages
{
    public class StagesFactory : IStagesFactory
    {
        private IEnemyFactory _enemyFactory;
        public StagesFactory(IEnemyFactory enemyFactory)
        {
            _enemyFactory = enemyFactory;
        }

        public IStage Create(StageConfig stageConfig)
        {
            switch (stageConfig)
            {
                case ClearAllEnemiesStageConfig clearAllEnemies:
                    return new ClearAllEnemiesStage(clearAllEnemies, _enemyFactory);
                
                default:
                    throw new ArgumentException($"Unknown stage config: {stageConfig}");
            }
        }
    }
}