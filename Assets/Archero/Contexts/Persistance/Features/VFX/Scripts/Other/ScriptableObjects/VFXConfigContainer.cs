using System.Collections.Generic;
using System.Linq;
using Archero.Template.Scripts.Utils;
using Template.Features.Config.Local;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    [CreateAssetMenu(fileName = "Config_VFX_Container", menuName = "SO/VFX/Config")]
    public class VFXConfigContainer : BaseLocalFeatureConfig
    {
        [SerializeField] private List<VFXConfig> _vFXContainer;
        
        public IReadOnlyList<VFXConfig> VFXConfigs => _vFXContainer;

        public string this[VFXType type] => _vFXContainer.FirstOrDefault
            (wind => wind.VFXType == type)?.Reference.GetPath();
        public static VFXConfigContainer Load()
        {
            return UnityEngine.Resources.Load<VFXConfigContainer>(VFXConstants.Resources.ConfigContainer);
        }
    }
}