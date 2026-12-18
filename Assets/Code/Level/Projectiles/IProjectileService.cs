using SpaceDefence.Configs;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public interface IProjectileService
    {
        int ActiveCount { get; }

        void Spawn(ProjectileType type, Vector3 muzzlePosition, Vector3 direction, bool isPowerShot);

        void DespawnAll();
    }
}
