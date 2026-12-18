using System.Collections.Generic;
using SpaceDefence.Environment;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public sealed class ObstacleHitResolver : IObstacleHitResolver
    {
        private readonly IReadOnlyList<ObstacleView> _obstacles;

        public ObstacleHitResolver(IReadOnlyList<ObstacleView> obstacles)
        {
            _obstacles = obstacles;
        }

        public bool TryFindFirst(Vector3 from, Vector3 to, out ObstacleHit hit)
        {
            hit = default;
            bool hasHit = false;

            for (int index = 0; index < _obstacles.Count; index++)
            {
                ObstacleView obstacle = _obstacles[index];
                if (!SegmentCircle.TryIntersect(from, to, obstacle.Position, obstacle.HitRadius, out float fraction))
                    continue;

                if (hasHit && fraction >= hit.Fraction)
                    continue;

                hasHit = true;
                hit = new ObstacleHit(obstacle, fraction);
            }

            return hasHit;
        }
    }
}
