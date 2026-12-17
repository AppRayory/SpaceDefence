using MoonChain.Configs;
using UnityEngine;

namespace MoonChain.Projectiles
{
    public interface IProjectileService
    {
        int ActiveCount { get; }

        void Spawn(ProjectileType type, Vector3 muzzlePosition, Vector3 direction);

        void DespawnAll();
    }
}
