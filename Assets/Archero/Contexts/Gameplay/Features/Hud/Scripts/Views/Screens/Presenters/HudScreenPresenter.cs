using Cysharp.Threading.Tasks;
using Template.Features.Presenters;

namespace Gameplay.Features.Hud
{
    public class HudScreenPresenter : IScreenPresenter<HudScreenPayload>
    {
        public void Init()
        {
            
        }

        public UniTask Activate(HudScreenPayload payload)
        {
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            
        }
    }
}