using System.Collections.Generic;
using Template.Features.Config.Local;
using UnityEngine;

namespace Template.Features.Popups
{
    [CreateAssetMenu(fileName = "Config_Popups", menuName = "SO/Template/Popup/Container")]
    public class PopupConfig : BaseLocalFeatureConfig
    {
        [SerializeField] private List<AddressablePopupEntry> _addressableEntries = new();

        public IEnumerable<PopupEntryBase> Entries => _addressableEntries;
    }
}