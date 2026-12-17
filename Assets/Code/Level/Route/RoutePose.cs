using UnityEngine;

namespace SpaceDefence.Route
{
    public readonly struct RoutePose
    {
        public readonly Vector3 Position;
        public readonly Vector3 Forward;

        public RoutePose(Vector3 position, Vector3 forward)
        {
            Position = position;
            Forward = forward;
        }
    }
}
