using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Template.Features.Popups;
using Template.Features.UIExtensions;
using TMPro;
using UnityEngine;

namespace Gameplay.Features.Stages
{
    [PopupType(PopupType.Win)]
    public class WinPopup : AnimatedPopup<EmptyPopupPayload>, IWinPopupView
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private UIButton _continueButton;
        [Header("Stars")]
        [SerializeField] private List<RectTransform> _stars;
        [SerializeField] private float _starDuration = 0.3f;
        [SerializeField] private float _starDelay = 0.1f;
        
        
        public event Action ContinueClicked;
        
        public override UniTask Activate(EmptyPopupPayload payload)
        {
            _continueButton.AssignAction(OnContinueClicked);
            return UniTask.CompletedTask;
        }

        public override UniTask Deactivate()
        {
            _continueButton.SetAvailability(false);
            return UniTask.CompletedTask;
        }
        
        public void SetTitle(string title)
        {
            _title.SetText(title);
        }

        protected override Tween BuildShowAnimation()
        {
            Tween baseTween = base.BuildShowAnimation();

            Sequence sequence = DOTween.Sequence();
            float starsStart = 0f;

            if (baseTween != null)
            {
                sequence.Append(baseTween);
                starsStart = baseTween.Duration();
            }

            for (int i = 0; i < _stars.Count; i++)
            {
                Transform star = _stars[i];
                float at = starsStart + i * _starDelay;

                sequence.Insert(at, star.DOScale(1f, _starDuration).SetEase(Ease.OutBack));
                sequence.Insert(at, star.DOLocalRotate(Vector3.forward * 360f, _starDuration, RotateMode.LocalAxisAdd)
                    .SetEase(Ease.OutCubic));
            }

            return sequence;
        }
        
        protected override void ApplyBodyHiddenState()
        {
            base.ApplyBodyHiddenState();

            foreach (Transform star in _stars)
            {
                star.localScale = Vector3.zero;
                star.localRotation = Quaternion.identity;
            }
        }
        
        private void OnContinueClicked()
        {
            ContinueClicked?.Invoke();
        }
    }
}