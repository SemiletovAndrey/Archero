using System;
using DG.Tweening;
using Template.Features.UIExtensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Features.Abilities
{
    public class SelectableAbilityView : MonoBehaviour, IView
    {
        public event Action Clicked;
        
        [SerializeField] private CanvasGroup _canvasGroup;
        
        [SerializeField] private UIButton _button;
        
        [SerializeField] private AbilityIcon _abilityIcon;
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private TextMeshProUGUI _description;
        
        [SerializeField] private TextMeshProUGUI _textOnTablet;

        [SerializeField] private Image _selectedImage;

        private Sequence _currentAnimation;
        private float _startYOffset = -100;
        
        public AbilityIcon AbilityIcon => _abilityIcon;
        
        private const float Duration = 0.4f;

        private void Awake()
        {
            ResetView();
        }

        private void OnEnable()
        {
            _button.AssignAction(OnClicked);
        }

        private void OnDestroy()
        {
            _currentAnimation?.Kill();
        }

        public void SetName(string name)
        {
            _name.text = name;
        }

        public void SetDescription(string description)
        {
            _description.text = description;
        }

        public void SetTextOnTablet(string text)
        {
            _textOnTablet.text = text;
        }

        public void Select()
        {
            _selectedImage.gameObject.SetActive(true);
        }

        public void Deselect()
        {
            _selectedImage.gameObject.SetActive(false);
        }

        public void ResetView()
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.transform.localPosition = new Vector3(
                _canvasGroup.transform.localPosition.x, 0f, _canvasGroup.transform.localPosition.z);
            Deselect();
        }

        public Tween BuildShow()
        {
            return DOTween.Sequence()
                .Append(_canvasGroup.DOFade(1f, Duration).From(0f))
                .Join(_canvasGroup.transform.DOLocalMoveY(0f, Duration).From(_startYOffset));
        }

        public Tween BuildHide()
        {
            return DOTween.Sequence()
                .Append(_canvasGroup.DOFade(0f, Duration))
                .Join(_canvasGroup.transform.DOLocalMoveY(_startYOffset, Duration));
        }
        
        private void OnClicked()
        {
            Clicked?.Invoke();
        }
    }
}