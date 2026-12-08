using System;
using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;
using Template.Features.Presenters;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LifeCycle
{
    public class EntityHealthPresenter : IDefaultClassPresenter
    {
        private BarWithText _bar;
        private Entity _entity;
        private ReactiveVariable<TeamsType> _team;
        private ReactiveVariable<float> _health;
        private ReactiveVariable<float> _maxHealth;
        
        private List<IDisposable> _disposables = new();

        public EntityHealthPresenter(BarWithText bar, Entity entity)
        {
            _bar = bar;
            _entity = entity;
        }
        
        public BarWithText Bar => _bar;

        public void Init()
        {
            _health = _entity.Get<CurrentHealth>();
            _maxHealth = _entity.Get<MaxHealth>();
            _team = _entity.Get<Team>();
            
            _disposables.Add(_health.Subscribe(OnHealthChanged));
            _disposables.Add(_maxHealth.Subscribe(OnMaxHealthChanged));
            _disposables.Add(_team.Subscribe(OnTeamChanged));

            UpdateHealth();
            UpdateFillerColorBy(_team.Value);
        }
        
        public void Dispose()
        {
            foreach (var disposable in _disposables)
            {
                disposable.Dispose();
            }
        }

        private void OnTeamChanged(TeamsType arg1, TeamsType newValue) => UpdateFillerColorBy(newValue);

        private void OnMaxHealthChanged(float arg1, float newValue) => UpdateHealth(); 

        private void OnHealthChanged(float arg1, float newValue)  => UpdateHealth();
        
        private void UpdateFillerColorBy(TeamsType teamValue)
        {
            if(teamValue == TeamsType.MainHero)
                _bar.SetFillerColor(Color.green);
            else if(teamValue == TeamsType.Enemies)
                _bar.SetFillerColor(Color.red);
        }

        private void UpdateHealth()
        {
            _bar.UpdateText(_health.Value.ToString("0"));
            _bar.UpdateSlider(_health.Value /  _maxHealth.Value);
        }
    }
}