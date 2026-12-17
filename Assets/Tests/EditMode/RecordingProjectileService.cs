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

        public int ActiveCount => MuzzlePositions.Count;

        public void Spawn(ProjectileType type, Vector3 muzzlePosition, Vector3 direction)
        {
            MuzzlePositions.Add(muzzlePosition);
            Directions.Add(direction);
        }

        public void DespawnAll()
        {
            MuzzlePositions.Clear();
            Directions.Clear();
        }
    }
}
