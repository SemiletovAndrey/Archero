using System.Collections.Generic;
using Archero.Template.Scripts.Utils;
using Template.Features.Config.Local;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    [CreateAssetMenu(fileName = "Config_VFX_Container", menuName = "SO/VFX/Config")]
    public class VFXConfigContainer : BaseLocalFeatureConfig
    {
        [SerializeField] private List<VFXConfig> _vFXContainer;

        private Dictionary<VFXType, string> _addresses;

        public IReadOnlyList<VFXConfig> VFXConfigs => _vFXContainer;
        
        public string this[VFXType type] => TryGetAddress(type, out string address) ? address : null;

        public bool TryGetAddress(VFXType type, out string address)
        {
            if (_addresses == null)
                BuildLookup();

            return _addresses.TryGetValue(type, out address);
        }

        private void BuildLookup()
        {
            _addresses = new Dictionary<VFXType, string>();

            if (_vFXContainer == null)
                return;

            foreach (VFXConfig config in _vFXContainer)
            {
                string address = config.Reference?.GetPath();

                if (string.IsNullOrEmpty(address))
                {
                    Debug.LogWarning($"[VFX] В конфиге у {config.VFXType} не задан префаб.", this);
                    continue;
                }

                if (!_addresses.TryAdd(config.VFXType, address))
                    Debug.LogWarning($"[VFX] В конфиге {config.VFXType} указан несколько раз, используется первая запись.", this);
            }
        }
        
        private void OnValidate()
        {
            _addresses = null;
        }
    }
}
