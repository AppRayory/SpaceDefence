using System.Collections.Generic;
using SpaceDefence.Configs;

namespace SpaceDefence.Upgrades
{
    public interface IUpgradeService
    {
        int ShieldCharges { get; }

        int GetLevel(UpgradeId id);

        float GetBonus(UpgradeId id);

        IReadOnlyList<UpgradeOffer> CreateOffers();

        void Apply(UpgradeId id);

        void ResetRun();

        void RefillShield();

        bool TryUseShield();
    }
}
