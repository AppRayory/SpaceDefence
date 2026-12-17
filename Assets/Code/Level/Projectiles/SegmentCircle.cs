using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public static class SegmentCircle
    {
        private const float MinSegmentSqrLength = 0.000001f;

        public static bool TryIntersect(Vector3 from, Vector3 to, Vector3 center, float radius, out float fraction)
        {
            fraction = 0f;
            Vector2 offset = new Vector2(from.x - center.x, from.z - center.z);
            Vector2 segment = new Vector2(to.x - from.x, to.z - from.z);
            float outside = offset.sqrMagnitude - radius * radius;
            if (outside <= 0f)
                return true;

            float a = segment.sqrMagnitude;
            if (a < MinSegmentSqrLength)
                return false;

            float halfB = Vector2.Dot(offset, segment);
            float discriminant = halfB * halfB - a * outside;
            if (discriminant < 0f)
                return false;

            fraction = (-halfB - Mathf.Sqrt(discriminant)) / a;
            return fraction >= 0f && fraction <= 1f;
        }
    }
}
