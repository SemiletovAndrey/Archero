using System;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public class ParentForVFX : MonoBehaviour
    {
        private void OnEnable()
        {
            transform.SetParent(null, false);
        }
    }
}
