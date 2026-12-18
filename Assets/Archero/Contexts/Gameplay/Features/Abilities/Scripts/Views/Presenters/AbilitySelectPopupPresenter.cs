using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Features.Abilities.Scripts.Other.Features.AbilitiesDroping;
using Gameplay.Features.EntityCore.Features.LevelUp;
using Gameplay.Features.MainHero;
using Persistance.Features.EntityCore;
using Template.Features.Popups;
using Template.Features.Presenters;

namespace Gameplay.Features.Abilities.Presenters
{
    public class AbilitySelectPopupPresenter : IPopupPresenter<AbilitySelectPopupPayload>
    {
        private const int AbilitiesCount = 3;

        private const string Title = "LEVEL {0} IN THIS ADVENTURE";
        private const string SelectAbilityText = "Select Ability";

        private readonly ISelectionAbilityPopupView _abilityPopupView;

        private readonly IAbilityDropService _abilityDropService;
        private readonly IPresenterFactory _presenterFactory;
        private readonly IMainHeroHolderService _mainHeroHolderService;
        private readonly IAbilityService _abilityService;

        private Entity _entity;
        private List<SelectableAbilityPresenter> _presenters = new List<SelectableAbilityPresenter>();
        private SelectableAbilityPresenter _selectedPresenter;

        private int _level;

        public AbilitySelectPopupPresenter(ISelectionAbilityPopupView abilityPopupView,
            IAbilityDropService abilityDropService, IPresenterFactory presenterFactory,
            IMainHeroHolderService mainHeroHolderService, IAbilityService abilityService)
        {
            _abilityPopupView = abilityPopupView;
            _abilityDropService = abilityDropService;
            _presenterFactory = presenterFactory;
            _mainHeroHolderService = mainHeroHolderService;
            _abilityService = abilityService;
        }

        public void Init()
        {
            _entity = _mainHeroHolderService.MainHero;
            _abilityPopupView.SetAdditionalText(SelectAbilityText);
            _abilityPopupView.SelectButtonOff();

            _abilityPopupView.SelectButtonClicked += OnSelectButtonClicked;

            List<AbilityConfig> dropOptions = _abilityDropService.Drop(AbilitiesCount, _entity);

            for (int i = 0; i < dropOptions.Count; i++)
            {
                SelectableAbilityView selectableAbilityView = _abilityPopupView.SelectableAbilityListView.Create();

                SelectableAbilityPresenter presenter = new(_entity, dropOptions[i], selectableAbilityView,
                    _abilityService);

                presenter.Selected += OnPresenterSelected;
                presenter.Init();
                
                _presenters.Add(presenter);
            }
        }

        public UniTask Activate(AbilitySelectPopupPayload payload)
        {
            _level = payload.Level;
            _abilityPopupView.SetTitle(string.Format(Title, _level));
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            _abilityPopupView.SelectButtonClicked -= OnSelectButtonClicked;

            foreach (SelectableAbilityPresenter presenter in _presenters)
            {
                presenter.Selected -= OnPresenterSelected;
                presenter.Dispose();
                _abilityPopupView.SelectableAbilityListView.Release(presenter.View);
            }

            _presenters.Clear();
            _selectedPresenter = null;
        }

        private void OnSelectButtonClicked()
        {
            _selectedPresenter.Provide();
        }
        
        private void OnPresenterSelected(SelectableAbilityPresenter selected)
        {
            _abilityPopupView.SelectButtonOn();
            _abilityPopupView.SelectableAbilityListView.Select(selected.View);
            _selectedPresenter = selected;
        }
    }
}