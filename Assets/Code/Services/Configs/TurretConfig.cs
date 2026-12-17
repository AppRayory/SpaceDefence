using UnityEngine;

namespace SpaceDefence.Configs
{
    [CreateAssetMenu(menuName = "SpaceDefence/Turret Config", fileName = CONFIG_NAME)]
    public sealed class TurretConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "TurretConfig";

        [SerializeField] private ProjectileType _projectile = ProjectileType.Plasma;

        [Tooltip("Time between shots while the finger is down, seconds.")]
        [SerializeField, Min(0.02f)] private float _fireInterval = 0.2f;

        [Tooltip("How fast the turret turns to the finger. Higher is faster.")]
        [SerializeField, Min(0.1f)] private float _rotationSharpness = 18f;

        [Tooltip("A touch closer than this to the turret keeps the previous direction, meters.")]
        [SerializeField, Min(0f)] private float _aimDeadZone = 0.6f;

        [Tooltip("Distance from the turret axis to the point where shots appear, meters.")]
        [SerializeField, Min(0f)] private float _muzzleDistance = 1.45f;

        [Tooltip("Height of the plane that the finger points at, meters.")]
        [SerializeField] private float _aimPlaneHeight = 0.5f;

        [Tooltip("Touches above this angle below the horizon count as touches at it, degrees.")]
        [SerializeField, Range(1f, 45f)] private float _minAimPitch = 8f;

        [SerializeField, Min(1f)] private float _aimLineMaxLength = 32f;

        public ProjectileType Projectile => _projectile;
        public float FireInterval => _fireInterval;
        public float RotationSharpness => _rotationSharpness;
        public float AimDeadZone => _aimDeadZone;
        public float MuzzleDistance => _muzzleDistance;
        public float AimPlaneHeight => _aimPlaneHeight;
        public float MinAimPitch => _minAimPitch;
        public float AimLineMaxLength => _aimLineMaxLength;
    }
}
