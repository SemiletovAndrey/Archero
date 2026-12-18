using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Gameplay.Features.Abilities.Presenters;
using Gameplay.Features.EntityCore.Features.LevelUp;
using Gameplay.Features.MainHero;
using Gameplay.Features.Pause;
using Persistance.Features.EntityCore;
using Template.Features.Popups;

namespace Gameplay.Features.Abilities
{
    public class DropAbilityOnMainHeroLevelUpService : IDropAbilityOnMainHeroLevelUpService, IDisposable
    {
        private readonly IMainHeroHolderService _mainHeroHolderService;
        private readonly IPopupSystem _popupSystem;
        private readonly IPauseService _pauseService;

        private Queue<int> _levelUpRequests = new();
        private bool _isSelectingAbility;

        private BasePopupT<AbilitySelectPopupPayload> _abilityPopup;

        private IDisposable _heroRegisteredDisposable;
        private IDisposable _heroLevelChangedDisposable;
        private CancellationTokenSource _cts;

        public DropAbilityOnMainHeroLevelUpService(IMainHeroHolderService mainHeroHolderService,
            IPopupSystem popupSystem, IPauseService pauseService)
        {
            _mainHeroHolderService = mainHeroHolderService;
            _popupSystem = popupSystem;
            _pauseService = pauseService;
        }
        
        public void Init()
        {
            _cts = new CancellationTokenSource();
            _heroRegisteredDisposable = _mainHeroHolderService.HeroRegisteredEvent.Subscribe(OnMainHeroRegistered);
        }

        public void Dispose()
        {
            _heroRegisteredDisposable?.Dispose();
            _heroLevelChangedDisposable?.Dispose();
            
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            _levelUpRequests.Clear();
            _isSelectingAbility = false;
        }

        private void OnMainHeroRegistered(Entity entity)
        {
            _heroLevelChangedDisposable = entity.Get<Level>().Subscribe(OnHeroLevelChanged);
        }

        private void OnHeroLevelChanged(int arg1, int currentLevel)
        {
            if (_cts == null || _cts.IsCancellationRequested)
                return;

            _levelUpRequests.Enqueue(currentLevel);

            if (_isSelectingAbility)
                return;

            SelectAbilityProcess(_cts.Token).Forget();
        }

        private async UniTask SelectAbilityProcess(CancellationToken ct)
        {
            _isSelectingAbility = true;

            try
            {
                while (_levelUpRequests.Count > 0)
                {
                    ct.ThrowIfCancellationRequested();

                    int level = _levelUpRequests.Dequeue();

                    _pauseService.Pause();
                    
                    var openedPopup = await _popupSystem
                        .Open<SelectionAbilityPopupView, AbilitySelectPopupPayload, ISelectionAbilityPopupView,
                            AbilitySelectPopupPresenter>(new(level))
                        .AttachExternalCancellation(ct);

                    _abilityPopup = openedPopup;

                    await WaitForPopupClosedAsync(openedPopup, ct);
                    
                    _pauseService.Resume();
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                _abilityPopup = null;
                _isSelectingAbility = false;

                if (_levelUpRequests.Count > 0 && !ct.IsCancellationRequested)
                {
                    SelectAbilityProcess(ct).Forget();
                }
            }
        }
        
        private UniTask WaitForPopupClosedAsync(BasePopup targetPopup, CancellationToken ct)
        {
            if (targetPopup == null)
                return UniTask.CompletedTask;

            var utcs = new UniTaskCompletionSource();

            void OnClosed(BasePopup closedPopup)
            {
                if (closedPopup != targetPopup)
                    return;

                _popupSystem.PopupClosed -= OnClosed;
                utcs.TrySetResult();
            }

            CancellationTokenRegistration registration = default;
            if (ct.CanBeCanceled)
            {
                registration = ct.Register(() =>
                {
                    _popupSystem.PopupClosed -= OnClosed;
                    utcs.TrySetCanceled(ct);
                });
            }

            _popupSystem.PopupClosed += OnClosed;

            return utcs.Task.ContinueWith(() => registration.Dispose());
        }
    }
}