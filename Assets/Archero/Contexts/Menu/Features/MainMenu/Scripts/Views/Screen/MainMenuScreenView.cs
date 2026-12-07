using System;
using Cysharp.Threading.Tasks;
using Persistance.Features.Wallet;
using Template.Features.ScreenNavigator;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Menu.Features.MainMenu.Scripts
{
    public class MainMenuScreenView : AnimatedActivatableScreen<MainMenuScreenPayload>, IMainMenuView
    {
        [SerializeField] private UIButton _openPopupButton;
        
        [SerializeField] private WalletView _walletView;
        
        public event Action OpenPopupClicked;
        
        public IWalletView WalletView => _walletView;
        
        public override UniTask Activate(MainMenuScreenPayload data)
        {
            _openPopupButton.AssignAction(OnOpenPopupClicked);
            return UniTask.CompletedTask;
        }

        public override UniTask Open(NavigationItemOpenPayload payload)
        {
            return base.Open(payload);
        }

        private void OnOpenPopupClicked()
        {
            OpenPopupClicked?.Invoke();
        }
    }
}