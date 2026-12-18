using System.Collections.Generic;
using SpaceDefence.Upgrades;

namespace SpaceDefence.Events
{
    public readonly struct OnUpgradeOffersGameEvent : IGameEventsData
    {
        public readonly IReadOnlyList<UpgradeOffer> Offers;

        public OnUpgradeOffersGameEvent(IReadOnlyList<UpgradeOffer> offers)
        {
            Offers = offers;
        }
    }
}
