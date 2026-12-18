using SpaceDefence.Configs;

namespace SpaceDefence.Events
{
    public readonly struct OnUpgradeChosenGameEvent : IGameEventsData
    {
        public readonly UpgradeId Id;

        public OnUpgradeChosenGameEvent(UpgradeId id)
        {
            Id = id;
        }
    }
}
