using Cysharp.Threading.Tasks;
using Gameplay.Features.Abilities;
using Gameplay.Features.Abilities.Presenters;
using Gameplay.Features.EntityCore.Features.LifeCycle;
using Template.Features.Popups;
using Template.Features.ScreenNavigator;
using Template.Features.UIExtensions;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.Hud
{
    public class HudScreenView : AnimatedActivatableScreen<HudScreenPayload>, IHudView
    {
        [field: SerializeField] public IconTextView StageIconTextView { get; private set; }
        [field: SerializeField] public EntitiesHealthDisplay EntitiesHealthDisplay { get; private set; }

        private IPopupSystem _popupSystem;

        [Inject]
        private void Construct(IPopupSystem popupSystem)
        {
            _popupSystem = popupSystem;
        }

        public override UniTask Activate(HudScreenPayload data)
        {
            return UniTask.CompletedTask;
        }

        public override UniTask Open(NavigationItemOpenPayload payload)
        {
            return base.Open(payload);
        }

        [ContextMenu("Show abilities")]
        public void ShowAbilities()
        {
            _popupSystem
                .Open<SelectionAbilityPopupView, EmptyPopupPayload, ISelectionAbilityPopupView,
                    AbilitySelectPopupPresenter>(new());
        }
    }
}