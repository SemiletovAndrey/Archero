using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.GameCore.Features.VFX
{
    [Serializable]
    public class VFXConfig
    {
        [field: SerializeField] public VFXType VFXType { get; private set; }
        [field: SerializeField] public AssetReference Reference { get; private set; }
        [field: SerializeField] public bool WarmUp { get; private set; }
    }
}
