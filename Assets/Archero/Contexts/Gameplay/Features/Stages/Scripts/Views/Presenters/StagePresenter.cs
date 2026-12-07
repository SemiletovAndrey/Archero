using System;
using Template.Features.Presenters;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Stages.Presenters
{
    public class StagePresenter : IDefaultClassPresenter
    {
        private readonly IconTextView _view;
        private readonly IStageProviderService _stageProvider;

        private IDisposable _currentStageNumberChangedDisposable;

        public StagePresenter(IconTextView view, IStageProviderService stageProvider)
        {
            _view = view;
            _stageProvider = stageProvider;
        }

        public void Init()
        {
            _currentStageNumberChangedDisposable = _stageProvider.CurrentStageNumber.Subscribe(OnNextStageIndexChanged);

            UpdateStageNumber();
        }

        public void Dispose()
        {
            _currentStageNumberChangedDisposable?.Dispose();
        }
        
        private void OnNextStageIndexChanged(int arg1, int arg2)
        {
            UpdateStageNumber();
        }
        
        private void UpdateStageNumber()
        {
            _view.SetText($"{_stageProvider.CurrentStageNumber.Value} / {_stageProvider.StagesCount}");
        }
    }
}