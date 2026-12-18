using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Events;
using SpaceDefence.PlayerInput;
using SpaceDefence.Projectiles;
using SpaceDefence.Updater;
using SpaceDefence.Upgrades;
using UnityEngine;

namespace SpaceDefence.Turret
{
    public sealed class TurretService : ITurretService, IUpdatable
    {
        private const float MinConvergenceDistance = 4f;

        private readonly TurretConfig _turretConfig;
        private readonly UpgradesConfig _upgradesConfig;
        private readonly LevelAnchors _anchors;
        private readonly AimProjector _aimProjector;
        private readonly ILevelInputService _input;
        private readonly IProjectileService _projectiles;
        private readonly IModuleHitResolver _hitResolver;
        private readonly IObstacleHitResolver _obstacleResolver;
        private readonly IUpgradeService _upgrades;
        private readonly IEventsService _events;
        private ModuleInstance _target;
        private float _yaw;
        private float _targetYaw;
        private float _cooldown;
        private int _barrelIndex;
        private int _shotCount;

        public bool IsActive { get; private set; }
        public bool IsFiring => IsActive && _input.IsHolding;
        public bool HasAimContact { get; private set; }
        public float AimLength { get; private set; }
        public Vector3 AimDirection => Quaternion.Euler(0f, _yaw, 0f) * Vector3.forward;

        public TurretService(
            TurretConfig turretConfig,
            UpgradesConfig upgradesConfig,
            LevelAnchors anchors,
            AimProjector aimProjector,
            ILevelInputService input,
            IProjectileService projectiles,
            IModuleHitResolver hitResolver,
            IObstacleHitResolver obstacleResolver,
            IUpgradeService upgrades,
            IEventsService events)
        {
            _turretConfig = turretConfig;
            _upgradesConfig = upgradesConfig;
            _anchors = anchors;
            _aimProjector = aimProjector;
            _input = input;
            _projectiles = projectiles;
            _hitResolver = hitResolver;
            _obstacleResolver = obstacleResolver;
            _upgrades = upgrades;
            _events = events;
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
            if (!isActive)
                SetTarget(null);
        }

        public void AimAt(Vector3 worldPosition)
        {
            SetTargetYaw(worldPosition);
            _yaw = _targetYaw;
        }

        public void ResetFire()
        {
            _cooldown = 0f;
            _barrelIndex = 0;
            _shotCount = 0;
            SetTarget(null);
        }

        public void OnUpdate(float deltaTime)
        {
            if (_input.IsHolding)
                SetTargetYaw(_aimProjector.GetAimPoint(_input.ScreenPosition));

            _yaw = Mathf.LerpAngle(_yaw, _targetYaw, 1f - Mathf.Exp(-_turretConfig.RotationSharpness * deltaTime));
            UpdateAimLine();
            UpdateFire(deltaTime);
        }

        private void SetTargetYaw(Vector3 worldPosition)
        {
            Vector3 direction = worldPosition - _anchors.TurretPosition;
            direction.y = 0f;
            if (direction.magnitude > _turretConfig.AimDeadZone)
                _targetYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }

        private void UpdateFire(float deltaTime)
        {
            _cooldown -= deltaTime;
            if (!_input.IsHolding)
            {
                _cooldown = Mathf.Max(0f, _cooldown);
                return;
            }

            if (_cooldown > 0f)
                return;

            _cooldown += _turretConfig.FireInterval / (1f + _upgrades.GetBonus(UpgradeId.RapidFire));
            Fire();
        }

        private void Fire()
        {
            Vector3 barrelOffset = Vector3.Cross(Vector3.up, AimDirection) * _anchors.BarrelOffsets[_barrelIndex];
            Vector3 muzzlePosition = _anchors.TurretPosition + AimDirection * _turretConfig.MuzzleDistance + barrelOffset;
            Vector3 aimPosition = _anchors.TurretPosition + AimDirection * Mathf.Max(AimLength, MinConvergenceDistance);
            Vector3 direction = (aimPosition - muzzlePosition).normalized;
            bool isPowerShot = IsPowerShot();
            _projectiles.Spawn(_turretConfig.Projectile, muzzlePosition, direction, isPowerShot);

            int spreadPairs = _upgrades.GetLevel(UpgradeId.SpreadShot);
            for (int pair = 1; pair <= spreadPairs; pair++)
            {
                float angle = _upgradesConfig.SpreadAngle * pair;
                _projectiles.Spawn(_turretConfig.Projectile, muzzlePosition, Quaternion.Euler(0f, angle, 0f) * direction, isPowerShot);
                _projectiles.Spawn(_turretConfig.Projectile, muzzlePosition, Quaternion.Euler(0f, -angle, 0f) * direction, isPowerShot);
            }

            _events.SendMessage(new OnShotFiredGameEvent(_barrelIndex));
            _barrelIndex = (_barrelIndex + 1) % _anchors.BarrelOffsets.Count;
        }

        private bool IsPowerShot()
        {
            _shotCount++;
            int level = _upgrades.GetLevel(UpgradeId.Overcharge);
            return level > 0 && _shotCount % _upgradesConfig.GetOverchargeInterval(level) == 0;
        }

        private void UpdateAimLine()
        {
            float maxLength = _turretConfig.AimLineMaxLength;
            Vector3 from = _anchors.TurretPosition + AimDirection * _turretConfig.MuzzleDistance;
            Vector3 to = _anchors.TurretPosition + AimDirection * maxLength;
            bool hasHit = _hitResolver.TryFindFirst(from, to, out ModuleHit hit);
            bool isBlocked = _obstacleResolver.TryFindFirst(from, to, out ObstacleHit obstacleHit) && (!hasHit || obstacleHit.Fraction < hit.Fraction);
            float fraction = isBlocked ? obstacleHit.Fraction : hit.Fraction;

            HasAimContact = hasHit || isBlocked;
            SetTarget(hasHit && !isBlocked ? hit.Module : null);
            AimLength = HasAimContact ? Mathf.Lerp(_turretConfig.MuzzleDistance, maxLength, fraction) : maxLength;
        }

        private void SetTarget(ModuleInstance target)
        {
            if (_target == target)
                return;

            if (_target != null)
                _target.View.SetTargeted(false);

            _target = target;

            if (_target != null)
                _target.View.SetTargeted(true);
        }
    }
}
