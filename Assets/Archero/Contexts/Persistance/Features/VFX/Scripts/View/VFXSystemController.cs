using System;
using UnityEngine;
using Zenject;

namespace Game.GameCore.Features.VFX
{
    public class VFXSystemController : MonoBehaviour
    {
        private IVFXSystem _vfxSystem;

        [Inject]
        public void Construct(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        private void OnDestroy()
        {
            _vfxSystem.UnloadAllVFXDispose();
        }
    }
}