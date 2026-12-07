using System;

namespace Gameplay.Features.Stages
{
    public interface IDefeatPopupView
    {
        public event Action RestartClicked;
        public event Action ExitClicked;
        
        public void SetTitle(string title);
    }
}