using UnityEngine;
using Zenject;

namespace Game.GameCore.Features.VFX
{
    /// <summary>Повесьте на объект сцены: при его уничтожении пул и Addressables VFX выгружаются.</summary>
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
            _vfxSystem?.UnloadAll();
        }
    }
}
