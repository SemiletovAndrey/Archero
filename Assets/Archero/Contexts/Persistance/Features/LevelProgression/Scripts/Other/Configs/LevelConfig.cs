using System.Collections.Generic;
using Gameplay.Features.Stages;
using Template.Features.Config.Local;
using UnityEngine;

namespace Persistance.Features.LevelProgression
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "SO/Persistence/LevelProgression/LevelConfig")]
    public class LevelConfig : BaseLocalFeatureConfig
    {
        [SerializeField] private List<StageConfig> _stageConfigs;
        
        public IReadOnlyList<StageConfig> StageConfigs => _stageConfigs;
    }
}