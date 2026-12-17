using System;
using SpaceDefence.Chain;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [Serializable]
    public sealed class ModuleSetup
    {
        public ModuleType Type;
        public ModuleInstance Prefab;

        [Min(1)]
        public int MaxHitPoints = 22;

        [Tooltip("A shot that passes closer than this to the module center hits it, meters.")]
        [Min(0.01f)]
        public float HitRadius = 0.72f;

        [Tooltip("Damage to both neighbours when this module is destroyed. Zero for regular modules.")]
        [Min(0)]
        public int NeighbourBlastDamage;

        [Min(0)]
        public int PrewarmCount = 1;
    }
}
