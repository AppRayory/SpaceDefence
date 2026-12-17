using SpaceDefence.Configs;
using UnityEngine;

namespace SpaceDefence.Events
{
    public readonly struct OnModuleDestroyedGameEvent : IGameEventsData
    {
        public readonly int Index;
        public readonly ModuleType Type;
        public readonly Vector3 Position;

        public OnModuleDestroyedGameEvent(int index, ModuleType type, Vector3 position)
        {
            Index = index;
            Type = type;
            Position = position;
        }
    }
}
