using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [CreateAssetMenu(menuName = "SpaceDefence/Upgrades Config", fileName = CONFIG_NAME)]
    public sealed class UpgradesConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "UpgradesConfig";

        private const int MinOverchargeInterval = 2;

        [SerializeField] private UpgradeSetup[] _entries = Array.Empty<UpgradeSetup>();

        [Tooltip("How many cards the player chooses from after a wave.")]
        [SerializeField, Min(1)] private int _offerCount = 3;

        [Tooltip("Angle between neighbour bolts of a spread volley, degrees.")]
        [SerializeField, Min(0f)] private float _spreadAngle = 6f;

        [Tooltip("How long a cryo hit slows the chain, seconds.")]
        [SerializeField, Min(0f)] private float _cryoDuration = 2f;

        [Tooltip("A ricochet looks for the next robot within this distance, meters.")]
        [SerializeField, Min(0f)] private float _ricochetRange = 12f;

        [Tooltip("A ricochet prefers robots at least this far, so that the bounce is seen, meters.")]
        [SerializeField, Min(0f)] private float _ricochetMinDistance = 3f;

        [Tooltip("Without upgrades every shot with this number would be a power shot. Each Overcharge level lowers it by one.")]
        [SerializeField, Min(MinOverchargeInterval)] private int _overchargeBaseInterval = 7;

        [Tooltip("Damage multiplier of a power shot.")]
        [SerializeField, Min(1f)] private float _powerShotDamage = 4f;

        [Tooltip("Size multiplier of a power shot bolt.")]
        [SerializeField, Min(1f)] private float _powerShotScale = 1.8f;

        public IReadOnlyList<UpgradeSetup> Entries => _entries;
        public int OfferCount => _offerCount;
        public float SpreadAngle => _spreadAngle;
        public float CryoDuration => _cryoDuration;
        public float RicochetRange => _ricochetRange;
        public float RicochetMinDistance => _ricochetMinDistance;
        public float PowerShotDamage => _powerShotDamage;
        public float PowerShotScale => _powerShotScale;

        public int GetOverchargeInterval(int level)
        {
            return Mathf.Max(MinOverchargeInterval, _overchargeBaseInterval - level);
        }

        public UpgradeSetup GetSetup(UpgradeId id)
        {
            foreach (UpgradeSetup setup in _entries)
            {
                if (setup.Id == id)
                    return setup;
            }

            throw new ArgumentException($"UpgradesConfig has no upgrade {id}.", nameof(id));
        }
    }
}
