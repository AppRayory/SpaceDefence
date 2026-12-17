using System.Collections.Generic;
using SpaceDefence.Configs;

namespace SpaceDefence.Events
{
    public readonly struct OnLevelStartedGameEvent : IGameEventsData
    {
        public readonly IReadOnlyList<ModuleType> Chain;

        public OnLevelStartedGameEvent(IReadOnlyList<ModuleType> chain)
        {
            Chain = chain;
        }
    }
}
