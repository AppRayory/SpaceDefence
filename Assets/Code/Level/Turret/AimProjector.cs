using SpaceDefence.Configs;
using UnityEngine;

namespace SpaceDefence.Turret
{
    public sealed class AimProjector
    {
        private readonly Camera _camera;
        private readonly TurretConfig _turretConfig;

        public AimProjector(Camera camera, TurretConfig turretConfig)
        {
            _camera = camera;
            _turretConfig = turretConfig;
        }

        public Vector3 GetAimPoint(Vector2 screenPosition)
        {
            return GetAimPoint(_camera.ScreenPointToRay(screenPosition), _turretConfig.AimPlaneHeight, _turretConfig.MinAimPitch);
        }

        public static Vector3 GetAimPoint(Ray ray, float planeHeight, float minPitch)
        {
            Vector3 direction = ray.direction;
            float horizontalLength = new Vector2(direction.x, direction.z).magnitude;
            direction.y = Mathf.Min(direction.y, -horizontalLength * Mathf.Tan(minPitch * Mathf.Deg2Rad));

            float distance = (planeHeight - ray.origin.y) / direction.y;
            Vector3 point = ray.origin + direction * distance;
            return new Vector3(point.x, 0f, point.z);
        }
    }
}
