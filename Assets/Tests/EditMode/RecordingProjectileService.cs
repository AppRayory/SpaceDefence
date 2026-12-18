using System.Collections.Generic;
using SpaceDefence.Configs;
using SpaceDefence.Projectiles;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class RecordingProjectileService : IProjectileService
    {
        public readonly List<Vector3> MuzzlePositions = new List<Vector3>();
        public readonly List<Vector3> Directions = new List<Vector3>();
        public readonly List<bool> PowerShots = new List<bool>();

        public int ActiveCount => MuzzlePositions.Count;

        public void Spawn(ProjectileType type, Vector3 muzzlePosition, Vector3 direction, bool isPowerShot)
        {
            MuzzlePositions.Add(muzzlePosition);
            Directions.Add(direction);
            PowerShots.Add(isPowerShot);
        }

        public void DespawnAll()
        {
            MuzzlePositions.Clear();
            Directions.Clear();
            PowerShots.Clear();
        }
    }
}
