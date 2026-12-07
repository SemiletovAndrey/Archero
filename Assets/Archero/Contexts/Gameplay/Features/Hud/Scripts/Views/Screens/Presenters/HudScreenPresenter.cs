using Cysharp.Threading.Tasks;
using Gameplay.Features.Stages.Presenters;
using Template.Features.Presenters;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Hud
{
    public class HudScreenPresenter : IScreenPresenter<HudScreenPayload>
    {
        private readonly IPresenterFactory _presenterFactory;
        private readonly IHudView _view;
        
        private StagePresenter _presenter;

        public HudScreenPresenter(IPresenterFactory presenterFactory, IHudView view)
        {
            _presenterFactory = presenterFactory;
            _view = view;
        }

        public void Init()
        {
            _presenter = _presenterFactory.Create<StagePresenter, IconTextView>(_view.StageIconTextView);
            _presenter.Init();
        }

        public UniTask Activate(HudScreenPayload payload)
        {
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            
        }
    }
}