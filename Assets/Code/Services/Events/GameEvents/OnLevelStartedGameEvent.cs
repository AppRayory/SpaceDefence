using System.Collections.Generic;
using MoonChain.Configs;

namespace MoonChain.Events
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
