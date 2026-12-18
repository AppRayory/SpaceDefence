using SpaceDefence.Configs;
using SpaceDefence.Core;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Turret
{
    public sealed class AimLineView : MonoBehaviour
    {
        private const float GroundPitch = 90f;
        private const float MinBeamLength = 0.01f;

        private static readonly int BeamLengthId = Shader.PropertyToID("_BeamLength");
        private static readonly int EndFadeId = Shader.PropertyToID("_EndFade");
        private static readonly int AlphaId = Shader.PropertyToID("_Alpha");

        [SerializeField] private Renderer _beam;
        [SerializeField] private Renderer _impact;
        [SerializeField, Min(0.01f)] private float _beamWidth = 0.8f;
        [SerializeField, Min(0.01f)] private float _impactSize = 3.2f;
        [SerializeField] private float _height = 0.4f;
        [SerializeField, Min(0.01f)] private float _hitEndFade = 0.1f;
        [SerializeField, Min(0.01f)] private float _missEndFade = 5f;
        [SerializeField, Range(0f, 1f)] private float _idleAlpha = 0.5f;

        private MaterialPropertyBlock _properties;
        private ITurretService _turret;
        private TurretConfig _turretConfig;
        private LevelAnchors _anchors;

        [Inject]
        private void Construct(ITurretService turret, TurretConfig turretConfig, LevelAnchors anchors)
        {
            _turret = turret;
            _turretConfig = turretConfig;
            _anchors = anchors;
            _properties = new MaterialPropertyBlock();
        }

        private void LateUpdate()
        {
            bool isActive = _turret.IsActive;
            _beam.enabled = isActive;
            _impact.enabled = isActive && _turret.HasAimContact;
            if (!isActive)
                return;

            UpdateBeam();
            UpdateImpact();
        }

        private void UpdateBeam()
        {
            float length = Mathf.Max(MinBeamLength, _turret.AimLength - _turretConfig.MuzzleDistance);
            Transform beam = _beam.transform;
            beam.SetPositionAndRotation(
                GetPoint(_turretConfig.MuzzleDistance + length * 0.5f),
                Quaternion.LookRotation(_turret.AimDirection) * Quaternion.Euler(GroundPitch, 0f, 0f));
            beam.localScale = new Vector3(_beamWidth, length, 1f);

            _properties.SetFloat(BeamLengthId, length);
            _properties.SetFloat(EndFadeId, _turret.HasAimContact ? _hitEndFade : _missEndFade);
            _properties.SetFloat(AlphaId, GetAlpha());
            _beam.SetPropertyBlock(_properties);
        }

        private void UpdateImpact()
        {
            if (!_turret.HasAimContact)
                return;

            Transform impact = _impact.transform;
            impact.SetPositionAndRotation(GetPoint(_turret.AimLength), Quaternion.Euler(GroundPitch, 0f, 0f));
            impact.localScale = new Vector3(_impactSize, _impactSize, 1f);
            _impact.SetPropertyBlock(_properties);
        }

        private Vector3 GetPoint(float distance)
        {
            return _anchors.TurretPosition + _turret.AimDirection * distance + Vector3.up * _height;
        }

        private float GetAlpha()
        {
            return _turret.IsFiring ? 1f : _idleAlpha;
        }
    }
}
