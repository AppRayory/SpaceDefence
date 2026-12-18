using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public interface IObstacleHitResolver
    {
        bool TryFindFirst(Vector3 from, Vector3 to, out ObstacleHit hit);
    }
}
