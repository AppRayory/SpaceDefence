using UnityEngine;

namespace SpaceDefence.Events
{
    public readonly struct OnWeakModuleExplodedGameEvent : IGameEventsData
    {
        public readonly Vector3 Position;

        public OnWeakModuleExplodedGameEvent(Vector3 position)
        {
            Position = position;
        }
    }
}
