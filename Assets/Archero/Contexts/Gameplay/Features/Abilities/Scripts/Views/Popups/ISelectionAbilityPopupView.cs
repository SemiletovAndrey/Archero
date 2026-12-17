using System;

namespace Gameplay.Features.Abilities
{
    public interface ISelectionAbilityPopupView
    {
        public event Action SelectButtonClicked;
        public SelectableAbilityListView SelectableAbilityListView { get; }
        public void SetTitle(string title);
        public void SelectButtonOn();
        public void SelectButtonOff();
        public void SetAdditionalText(string text);
    }
}