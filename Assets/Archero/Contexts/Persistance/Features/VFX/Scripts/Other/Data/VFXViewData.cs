using System;
using Game.GameCore.Features.VFX;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    [Serializable]
    public class VFXViewData
    {
        public VFXType VFXType;
        public Transform VFXTransform;
    }
}