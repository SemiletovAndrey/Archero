using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public struct VFXPlayOptions
    {
        public float Duration;

        public Color? Color;

        public float? Scale;

        public Vector3? Position;

        public bool NoPool;
    }
}
