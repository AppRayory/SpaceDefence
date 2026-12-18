using SpaceDefence.Environment;
using UnityEngine;

namespace SpaceDefence.Events
{
    public readonly struct OnObstacleHitGameEvent : IGameEventsData
    {
        public readonly ObstacleView Obstacle;
        public readonly Vector3 Position;

        public OnObstacleHitGameEvent(ObstacleView obstacle, Vector3 position)
        {
            Obstacle = obstacle;
            Position = position;
        }
    }
}
