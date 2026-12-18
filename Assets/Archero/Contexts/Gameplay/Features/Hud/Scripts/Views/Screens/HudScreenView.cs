using Cysharp.Threading.Tasks;
using Gameplay.Features.Abilities;
using Gameplay.Features.Abilities.Presenters;
using Gameplay.Features.EntityCore.Features.LevelUp;
using Gameplay.Features.EntityCore.Features.LifeCycle;
using Gameplay.Features.MainHero;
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
        [field: SerializeField] public BarWithText ExperienceBarWithText { get; private set; }

        private IPopupSystem _popupSystem;
        private IMainHeroHolderService _mainHeroHolderService;

        [Inject]
        private void Construct(IPopupSystem popupSystem, IMainHeroHolderService mainHeroHolderService)
        {
            _popupSystem = popupSystem;
            _mainHeroHolderService = mainHeroHolderService;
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
            _mainHeroHolderService.MainHero.Get<Experience>().Value += 440;
        }
    }
}