using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.MainHero
{
    public interface IMainHeroHolderService
    {
        void Init();
        IReadOnlyEvent<Entity> HeroRegisteredEvent { get; }
        Entity MainHero { get; }
    }
}