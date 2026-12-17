using System;
using SpaceDefence.Projectiles;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [Serializable]
    public sealed class ProjectileSetup
    {
        public ProjectileType Type;
        public ProjectileInstance Prefab;

        [Min(0.1f)]
        public float Speed = 34f;

        [Min(0.1f)]
        public float MaxDistance = 34f;

        [Min(1)]
        public int Damage = 1;

        [Tooltip("Height at the muzzle, meters. Visual only.")]
        public float StartHeight = 0.95f;

        [Tooltip("Height in flight, meters. Visual only.")]
        public float FlightHeight = 0.75f;

        [Min(0)]
        public int PrewarmCount = 12;
    }
}
