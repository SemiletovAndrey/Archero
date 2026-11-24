using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Features.Stages
{
    [CreateAssetMenu(fileName = ("ClearAllEnemiesStage"), menuName = "SO/Gameplay/Stages/ClearAllEnemiesStageConfig")]
    public class ClearAllEnemiesStageConfig : StageConfig
    {
        [SerializeField] private List<EnemyItemConfig> _enemyItemConfigs;

        public IReadOnlyList<EnemyItemConfig> EnemyItemConfigs => _enemyItemConfigs;
    }
}