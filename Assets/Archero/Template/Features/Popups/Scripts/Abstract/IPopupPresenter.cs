using System;
using Cysharp.Threading.Tasks;

namespace Template.Features.Popups
{
    public interface IPopupPresenter<in TPayload> : IDisposable
    {
        void Init();
        UniTask Activate(TPayload payload);
    }
}
