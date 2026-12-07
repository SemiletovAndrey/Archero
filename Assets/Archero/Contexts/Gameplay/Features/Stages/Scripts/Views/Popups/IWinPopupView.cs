using System;

namespace Gameplay.Features.Stages
{
    public interface IWinPopupView
    {
        public event Action ContinueClicked;

        public void SetTitle(string title);
    }
}