using System;
using Cysharp.Threading.Tasks;

namespace Template.Features.Popups
{
    public interface IPopupPresenter<in TPayload> : IDisposable
    {
        public void Init();
        public UniTask Activate(TPayload payload);
    }
}
