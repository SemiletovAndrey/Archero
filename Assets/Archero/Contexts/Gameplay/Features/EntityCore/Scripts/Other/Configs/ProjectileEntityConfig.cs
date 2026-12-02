using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore
{
    [CreateAssetMenu(fileName = "Config_ProjectileEntity", menuName = "SO/Gameplay/EntityData/ProjectileEntity")]
    public class ProjectileEntityConfig : BaseEntityDataConfig
    {
        [field: SerializeField] public float MoveSpeed { get; private set; } = 25;
        [field: SerializeField] public float RotationSpeed { get; private set; } = 9999;
    }
}