using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Events;
using SpaceDefence.PlayerInput;
using SpaceDefence.Projectiles;
using SpaceDefence.Updater;
using UnityEngine;

namespace SpaceDefence.Turret
{
    public sealed class TurretService : ITurretService, IUpdatable
    {
        private const float MinConvergenceDistance = 4f;

        private readonly TurretConfig _turretConfig;
        private readonly LevelAnchors _anchors;
        private readonly AimProjector _aimProjector;
        private readonly ILevelInputService _input;
        private readonly IProjectileService _projectiles;
        private readonly IModuleHitResolver _hitResolver;
        private readonly IEventsService _events;
        private ModuleInstance _target;
        private float _yaw;
        private float _targetYaw;
        private float _cooldown;
        private int _barrelIndex;

        public bool IsActive { get; private set; }
        public bool IsFiring => IsActive && _input.IsHolding;
        public bool HasTarget => _target != null;
        public float AimLength { get; private set; }
        public Vector3 AimDirection => Quaternion.Euler(0f, _yaw, 0f) * Vector3.forward;

        public TurretService(
            TurretConfig turretConfig,
            LevelAnchors anchors,
            AimProjector aimProjector,
            ILevelInputService input,
            IProjectileService projectiles,
            IModuleHitResolver hitResolver,
            IEventsService events)
        {
            _turretConfig = turretConfig;
            _anchors = anchors;
            _aimProjector = aimProjector;
            _input = input;
            _projectiles = projectiles;
            _hitResolver = hitResolver;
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

            _cooldown += _turretConfig.FireInterval;
            Fire();
        }

        private void Fire()
        {
            Vector3 barrelOffset = Vector3.Cross(Vector3.up, AimDirection) * _anchors.BarrelOffsets[_barrelIndex];
            Vector3 muzzlePosition = _anchors.TurretPosition + AimDirection * _turretConfig.MuzzleDistance + barrelOffset;
            Vector3 aimPosition = _anchors.TurretPosition + AimDirection * Mathf.Max(AimLength, MinConvergenceDistance);
            _projectiles.Spawn(_turretConfig.Projectile, muzzlePosition, (aimPosition - muzzlePosition).normalized);
            _events.SendMessage(new OnShotFiredGameEvent(_barrelIndex));
            _barrelIndex = (_barrelIndex + 1) % _anchors.BarrelOffsets.Count;
        }

        private void UpdateAimLine()
        {
            float maxLength = _turretConfig.AimLineMaxLength;
            Vector3 from = _anchors.TurretPosition + AimDirection * _turretConfig.MuzzleDistance;
            Vector3 to = _anchors.TurretPosition + AimDirection * maxLength;
            bool hasHit = _hitResolver.TryFindFirst(from, to, out ModuleHit hit);
            SetTarget(hasHit ? hit.Module : null);
            AimLength = hasHit ? Mathf.Lerp(_turretConfig.MuzzleDistance, maxLength, hit.Fraction) : maxLength;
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
