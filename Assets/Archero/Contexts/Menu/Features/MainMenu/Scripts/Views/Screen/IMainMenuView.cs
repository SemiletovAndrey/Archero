using System;
using Persistance.Features.Wallet;

namespace Menu.Features.MainMenu.Scripts
{
    public interface IMainMenuView
    {
        public IWalletView WalletView { get; }
        
        public event Action OpenPopupClicked;
    }
}