using SpaceDefence.Configs;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public readonly struct ProjectileLaunchData
    {
        public readonly ProjectileSetup Setup;
        public readonly Vector3 StartPosition;
        public readonly Vector3 Direction;

        public ProjectileLaunchData(ProjectileSetup setup, Vector3 startPosition, Vector3 direction)
        {
            Setup = setup;
            StartPosition = startPosition;
            Direction = direction;
        }
    }
}
