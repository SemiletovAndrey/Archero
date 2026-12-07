using System;
using Cysharp.Threading.Tasks;

namespace Template.Features.Popups
{
    public interface IPopupSystem
    {
        public event Action<BasePopup> PopupOpened;
        
        public event Action<BasePopup> PopupClosed;
        
        public event Action AllClosed;
        
        public int OpenedCount { get; }

        public bool IsOpen(PopupType popupType);
        
        public void Init(PopupConfig config);
        
        public UniTask Open(PopupType popupType);
        public UniTask<TPopup> Open<TPopup>() where TPopup : BasePopupT<EmptyPopupPayload>;
        public UniTask<TPopup> Open<TPopup, TPayload>(TPayload payload)
            where TPopup : BasePopupT<TPayload>
            where TPayload : IPopupPayload;

        /// <summary>
        /// Открывает попап и создаёт для него презентер (через IPresenterFactory контекста, в котором живёт система).
        /// Презентер создаётся до показа, получает Activate(payload) при каждом открытии
        /// и освобождается при закрытии попапа.
        /// </summary>
        public UniTask<TPopup> Open<TPopup, TPayload, TView, TPresenter>(TPayload payload)
            where TPopup : BasePopupT<TPayload>
            where TPayload : IPopupPayload
            where TView : class
            where TPresenter : class, IPopupPresenter<TPayload>;
    
        public UniTask Close(PopupType popupType);
        public UniTask Close<TPopup>() where TPopup : BasePopup;
        
        public UniTask CloseAll(params PopupType[] except);
        
        public UniTask Preload(PopupType popupType);
        public void Unload(PopupType popupType);
        public void UnloadAll(params PopupType[] except);
    }
}