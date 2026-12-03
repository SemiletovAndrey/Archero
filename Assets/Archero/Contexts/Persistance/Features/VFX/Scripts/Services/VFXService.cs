using Template.Features.Config;
using Template.Features.Config.Local;

namespace Game.GameCore.Features.VFX
{
    public class VFXService : IVFXService
    {
        private readonly ILocalConfigService _configService;
        private VFXConfigContainer _configContainer;

        public VFXService(ILocalConfigService configService)
        {
            _configService = configService;
        }

        public void Init()
        {
            _configContainer = _configService.GetConfig<VFXConfigContainer>();
        }

        public VFXConfigContainer GetConfig()
        {
            return _configContainer;
        }
    }
}
