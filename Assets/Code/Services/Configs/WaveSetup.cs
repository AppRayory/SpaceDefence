using System;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [Serializable]
    public sealed class WaveSetup
    {
        [Tooltip("Modules of this wave from the first to the last one.")]
        public ModuleType[] Chain = Array.Empty<ModuleType>();

        [Tooltip("Health of the robots, and the blast of a weak module, relative to the module config.")]
        [Min(0.1f)]
        public float HitPointsMultiplier = 1f;

        [Tooltip("Speed of the chain relative to the level config.")]
        [Min(0.1f)]
        public float SpeedMultiplier = 1f;
    }
}
