using System;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [Serializable]
    public sealed class UpgradeSetup
    {
        public UpgradeId Id;
        public string Title;

        [Tooltip("What the next level gives, shown on the card. {0} is the bonus of one level, {1} is an extra value of some upgrades.")]
        public string Description;

        public Sprite Icon;
        public Color Tint = Color.cyan;

        [Min(1)]
        public int MaxLevel = 3;

        [Tooltip("Bonus that every level adds. Its meaning depends on the upgrade.")]
        [Min(0f)]
        public float Step = 0.2f;
    }
}
