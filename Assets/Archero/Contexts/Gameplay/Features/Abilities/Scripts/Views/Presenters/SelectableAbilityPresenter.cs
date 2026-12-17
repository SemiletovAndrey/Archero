using System;
using Persistance.Features.EntityCore;
using Template.Features.Presenters;

namespace Gameplay.Features.Abilities.Presenters
{
    public class SelectableAbilityPresenter : IDefaultClassPresenter
    {
        public event Action<SelectableAbilityPresenter> Selected;
        
        private IAbilityService _abilityService;
        private Entity _entity;

        public SelectableAbilityPresenter(Entity entity, AbilityConfig abilityConfig,
            SelectableAbilityView view, IAbilityService abilityService)
        {
            _entity = entity;
            AbilityConfig = abilityConfig;
            View = view;
            _abilityService = abilityService;
        }
        
        public AbilityConfig AbilityConfig { get; }
        public SelectableAbilityView View { get; }

        public void Init()
        {
            View.SetName(AbilityConfig.Name);
            View.SetDescription(AbilityConfig.Description);
            View.AbilityIcon.SetIcon(AbilityConfig.Icon);
            
            View.AbilityIcon.HideLevel();
            View.SetTextOnTablet("NEW");

            View.Clicked += OnViewClicked;
        }

        public void Dispose()
        {
            View.Clicked -= OnViewClicked;
        }

        public void Provide()
        {
            _abilityService.Give(AbilityConfig, _entity);
        }
        
        private void OnViewClicked()
        {
            Selected?.Invoke(this);
        }
    }
}