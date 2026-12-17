using SpaceDefence.Configs;
using SpaceDefence.Core;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Turret
{
    public sealed class AimLineView : MonoBehaviour
    {
        private const int MaxDotCount = 50;
        private const float DotStep = 0.66f;
        private const float DotScrollSpeed = 2.2f;
        private const float DotRadius = 0.075f;
        private const float DistanceGrowth = 0.05f;
        private const float DotHeight = 0.4f;
        private const float StartOffset = 0.25f;
        private const float ReticleGrowth = 0.03f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Mesh _dotMesh;
        [SerializeField] private Material _dotMaterial;
        [SerializeField] private Transform _reticle;
        [SerializeField] private Color _color = Color.cyan;
        [SerializeField, Range(0f, 1f)] private float _idleAlpha = 0.5f;

        private readonly Matrix4x4[] _matrices = new Matrix4x4[MaxDotCount];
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
            if (_reticle.gameObject.activeSelf != _turret.IsActive)
                _reticle.gameObject.SetActive(_turret.IsActive);

            if (!_turret.IsActive)
                return;

            UpdateReticle();
            DrawDots();
        }

        private void UpdateReticle()
        {
            float scale = (_turret.HasTarget ? 1.15f : 0.8f) * (1f + _turret.AimLength * ReticleGrowth);
            _reticle.position = _anchors.TurretPosition + _turret.AimDirection * _turret.AimLength + Vector3.up * 0.3f;
            _reticle.localScale = Vector3.one * scale;
        }

        private void DrawDots()
        {
            int count = 0;
            float scroll = Mathf.Repeat(Time.time * DotScrollSpeed, 1f);

            for (int index = 0; index < MaxDotCount; index++)
            {
                float distance = _turretConfig.MuzzleDistance + StartOffset + (index + scroll) * DotStep;
                if (distance > _turret.AimLength - StartOffset)
                    break;

                Vector3 position = _anchors.TurretPosition + _turret.AimDirection * distance + Vector3.up * DotHeight;
                float radius = DotRadius * (1f + distance * DistanceGrowth);
                _matrices[count] = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one * radius);
                count++;
            }

            if (count == 0)
                return;

            Color color = _color;
            color.a *= _turret.IsFiring ? 1f : _idleAlpha;
            _properties.SetColor(BaseColorId, color);
            Graphics.DrawMeshInstanced(_dotMesh, 0, _dotMaterial, _matrices, count, _properties, UnityEngine.Rendering.ShadowCastingMode.Off, false);
        }
    }
}
