using SpaceDefence.Configs;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public readonly struct ProjectileLaunchData
    {
        public readonly ProjectileSetup Setup;
        public readonly Vector3 StartPosition;
        public readonly Vector3 Direction;
        public readonly float StartHeight;
        public readonly bool IsPowerShot;

        public ProjectileLaunchData(ProjectileSetup setup, Vector3 startPosition, Vector3 direction, float startHeight, bool isPowerShot)
        {
            Setup = setup;
            StartPosition = startPosition;
            Direction = direction;
            StartHeight = startHeight;
            IsPowerShot = isPowerShot;
        }
    }
}
