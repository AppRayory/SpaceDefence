using UnityEngine;

namespace SpaceDefence.Events
{
    public readonly struct OnModuleExplodedGameEvent : IGameEventsData
    {
        public readonly Vector3 Position;

        public OnModuleExplodedGameEvent(Vector3 position)
        {
            Position = position;
        }
    }
}
