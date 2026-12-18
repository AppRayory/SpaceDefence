using SpaceDefence.Configs;

namespace SpaceDefence.Upgrades
{
    public readonly struct UpgradeOffer
    {
        public readonly UpgradeSetup Setup;
        public readonly int Level;
        public readonly string Description;

        public UpgradeOffer(UpgradeSetup setup, int level, string description)
        {
            Setup = setup;
            Level = level;
            Description = description;
        }
    }
}
