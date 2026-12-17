using UnityEngine;

namespace SpaceDefence.Events
{
    public readonly struct OnAimPointerGameEvent : IGameEventsData
    {
        public readonly bool IsHolding;
        public readonly Vector2 ScreenPosition;

        public OnAimPointerGameEvent(bool isHolding, Vector2 screenPosition)
        {
            IsHolding = isHolding;
            ScreenPosition = screenPosition;
        }
    }
}
