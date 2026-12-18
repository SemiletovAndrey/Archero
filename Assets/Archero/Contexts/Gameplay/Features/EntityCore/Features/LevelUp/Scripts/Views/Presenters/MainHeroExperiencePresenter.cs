using System;
using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.MainHero;
using Persistance.Features.EntityCore;
using Template.Features.Config.Local;
using Template.Features.Presenters;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LevelUp
{
    public class MainHeroExperiencePresenter : IDefaultClassPresenter
    {
        private BarWithText _view;

        private IMainHeroHolderService _mainHeroHolderService;
        private ILocalConfigService _localConfigService;
        private ReactiveVariable<float> _experience;
        private ReactiveVariable<int> _currentLevel;

        private ExperienceForUpgradeLevelConfig _experienceForUpgradeLevelConfig;
        private List<IDisposable> _disposables = new List<IDisposable>();

        public MainHeroExperiencePresenter(BarWithText view, IMainHeroHolderService mainHeroHolderService,
            ILocalConfigService localConfigService)
        {
            _mainHeroHolderService = mainHeroHolderService;
            _view = view;
            _localConfigService = localConfigService;
        }

        public void Init()
        {
            _experienceForUpgradeLevelConfig = _localConfigService.GetConfig<ExperienceForUpgradeLevelConfig>();
            if (_mainHeroHolderService.MainHero != null)
            {
                OnMainHeroRegistered(_mainHeroHolderService.MainHero);
            }
            else
            {
                _disposables.Add(_mainHeroHolderService.HeroRegisteredEvent.Subscribe(OnMainHeroRegistered));
            }

        }

        public void Dispose()
        {
            foreach (var disposable in _disposables)
            {
                disposable?.Dispose();
            }
        }

        private void OnMainHeroRegistered(Entity entity)
        {
            _experience = entity.Get<Experience>();
            _currentLevel = entity.Get<Level>();

            _disposables.Add(_experience.Subscribe(OnCurrentExperienceChanged));
            _disposables.Add(_currentLevel.Subscribe(OnLevelChanged));

            UpdateBarText(_currentLevel.Value);
            UpdateCurrentExperience(_experience.Value);
        }

        private void OnLevelChanged(int arg1, int newLevel)
        {
            UpdateBarText(newLevel);
        }

        private void OnCurrentExperienceChanged(float arg1, float arg2)
        {
            UpdateCurrentExperience(_experience.Value);
        }

        private void UpdateBarText(int currentLevelValue)
        {
            _view.UpdateText($"Lvl. {currentLevelValue}");
        }

        private void UpdateCurrentExperience(float experienceValue)
        {
            _view.UpdateSlider(experienceValue /
                               _experienceForUpgradeLevelConfig.GetExperienceFor(_currentLevel.Value));
        }
    }
}