using System;
using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.EntityCore.Features.LevelUp
{
    public class LevelUpSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveVariable<float> _experience;
        private ReactiveVariable<int> _level;
        private ExperienceForUpgradeLevelConfig _experienceConfig;

        private IDisposable _experienceChangedDisposable;

        public LevelUpSystem(ExperienceForUpgradeLevelConfig experienceConfig)
        {
            _experienceConfig = experienceConfig;
        }

        public float CurrentLimitForExp => _experienceConfig.GetExperienceFor(_level.Value);

        public void OnInit(Entity entity)
        {
            _experience = entity.Get<Experience>();
            _level = entity.Get<Level>();

            _experienceChangedDisposable = _experience.Subscribe(OnExperienceChanged);
        }

        public void OnDispose()
        {
            _experienceChangedDisposable.Dispose();
        }
        
        private void OnExperienceChanged(float arg1, float newExperience)
        {
            while (newExperience >= CurrentLimitForExp && _level.Value < _experienceConfig.MaxLevel)
            {
                newExperience -= CurrentLimitForExp;
                _level.Value++;
            }
            
            _experience.Value = newExperience;
        }
    }
}