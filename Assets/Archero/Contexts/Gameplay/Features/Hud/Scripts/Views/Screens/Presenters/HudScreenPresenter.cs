using Cysharp.Threading.Tasks;
using Gameplay.Features.EntityCore.Features.LevelUp;
using Gameplay.Features.EntityCore.Features.LifeCycle;
using Gameplay.Features.Stages.Presenters;
using Template.Features.Presenters;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Hud
{
    public class HudScreenPresenter : IScreenPresenter<HudScreenPayload>
    {
        private readonly IPresenterFactory _presenterFactory;
        private readonly IHudView _view;

        private StagePresenter _stagePresenter;
        private EntityHealthDisplayPresenter _entityHealthDisplayPresenter;
        private MainHeroExperiencePresenter _mainHeroExperiencePresenter;

        public HudScreenPresenter(IPresenterFactory presenterFactory, IHudView view)
        {
            _presenterFactory = presenterFactory;
            _view = view;
        }

        public void Init()
        {
            CreateStagePresenter();
            CreateHealthBarDisplayPresenter();
            CreateExperienceDisplayPresenter();
        }

        public UniTask Activate(HudScreenPayload payload)
        {
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
        }

        private void CreateStagePresenter()
        {
            _stagePresenter = _presenterFactory.Create<StagePresenter, IconTextView>(_view.StageIconTextView);
            _stagePresenter.Init();
        }

        private void CreateHealthBarDisplayPresenter()
        {
            _entityHealthDisplayPresenter =
                _presenterFactory.Create<EntityHealthDisplayPresenter, IEntitiesHealthDisplay>(
                    _view.EntitiesHealthDisplay);
        }
        
        private void CreateExperienceDisplayPresenter()
        {
            _mainHeroExperiencePresenter =
                _presenterFactory.Create<MainHeroExperiencePresenter, BarWithText>(
                    _view.ExperienceBarWithText);
            _mainHeroExperiencePresenter.Init();
        }
    }
}