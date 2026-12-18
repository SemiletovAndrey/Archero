using System.Collections.Generic;
using Template.Features.Config.Local;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LevelUp
{
    [CreateAssetMenu(fileName = "Config_ExperienceForUpgradeLevel", menuName = "SO/Gameplay/ExperienceForUpgradeLevel")]
    public class ExperienceForUpgradeLevelConfig : BaseLocalFeatureConfig
    {
        [SerializeField] private List<float> _experienceForLevel;
        
        public int MaxLevel => _experienceForLevel.Count;
        
        public float GetExperienceFor(int levelValue)
        {
            return _experienceForLevel[levelValue - 1];
        }
    }
}