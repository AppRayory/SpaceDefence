using SpaceDefence.Environment;

namespace SpaceDefence.Projectiles
{
    public readonly struct ObstacleHit
    {
        public readonly ObstacleView Obstacle;
        public readonly float Fraction;

        public ObstacleHit(ObstacleView obstacle, float fraction)
        {
            Obstacle = obstacle;
            Fraction = fraction;
        }
    }
}
