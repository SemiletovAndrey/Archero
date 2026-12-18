using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Template.Features.Popups;
using Template.Features.UIExtensions;
using TMPro;
using UnityEngine;

namespace Gameplay.Features.Abilities
{
    [PopupType(PopupType.LevelUpAbilities)]
    public class SelectionAbilityPopupView : AnimatedPopup<AbilitySelectPopupPayload>, ISelectionAbilityPopupView
    {
        public event Action SelectButtonClicked;

        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _selectedAbilityText;

        [SerializeField] private UIButton _selectButton;
        [SerializeField] private SelectableAbilityListView _selectableAbilityListView;

        public SelectableAbilityListView SelectableAbilityListView => _selectableAbilityListView;

        public override UniTask Activate(AbilitySelectPopupPayload payload)
        {
            _selectButton.AssignAction(OnSelectButtonClicked);
            return UniTask.CompletedTask;
        }

        public override UniTask Deactivate()
        {
            SelectButtonOff();
            SelectButtonClicked = null;
            return UniTask.CompletedTask;
        }

        public void SetTitle(string title) => _titleText.text = title;
        
        public void SelectButtonOn() => _selectButton.gameObject.SetActive(true);
        
        public void SelectButtonOff() => _selectButton.gameObject.SetActive(false);
        
        public void SetAdditionalText(string text) => _selectedAbilityText.text = text;

        private void OnSelectButtonClicked()
        {
            SelectButtonClicked?.Invoke();
            CloseExternal();
        }
        
        protected override Tween BuildShowAnimation()
        {
            return Chain(base.BuildShowAnimation(), _selectableAbilityListView.BuildShow());
        }

        protected override Tween BuildHideAnimation()
        {
            return Overlap(_selectableAbilityListView.BuildHide(), base.BuildHideAnimation());
        }

        private static Tween Chain(Tween first, Tween second)
        {
            if (first == null) return second;
            if (second == null) return first;
            return DOTween.Sequence().Append(first).Append(second);
        }

        private static Tween Overlap(Tween first, Tween second)
        {
            if (first == null) return second;
            if (second == null) return first;
            return DOTween.Sequence().Join(first).Join(second);
        }
    }
}