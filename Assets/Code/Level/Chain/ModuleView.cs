using System;
using SpaceDefence.Core;
using SpaceDefence.Route;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Chain
{
    public sealed class ModuleView : MonoBehaviour
    {
        private const float HoverHeight = 0.12f;
        private const float HoverAmplitude = 0.07f;
        private const float HoverSpeed = 2.4f;
        private const float HoverPhase = 0.8f;
        private const float MaxBankAngle = 17f;
        private const float KickDistance = 0.2f;
        private const float KickDecay = 11f;
        private const float FlashDuration = 0.14f;
        private const float FlashStrength = 0.6f;
        private const float SquashDuration = 0.18f;
        private const float SquashStrength = 0.22f;
        private const float PopDuration = 0.16f;
        private const float PopGrowth = 0.48f;
        private const float HopDuration = 1.2f;
        private const float HopHeight = 0.4f;
        private const float LookAtCameraWeight = 0.6f;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Transform _scalePivot;
        [SerializeField] private Transform _bodyPivot;
        [SerializeField] private Transform _headPivot;

        [Tooltip("Holds the health segments. Tilts with the body and turns with the head.")]
        [SerializeField] private Transform _healthPivot;

        [SerializeField] private Renderer[] _flashRenderers = Array.Empty<Renderer>();
        [SerializeField] private GameObject[] _outlines = Array.Empty<GameObject>();

        [Tooltip("Health segments. They go out from the last one to the first one.")]
        [SerializeField] private GameObject[] _segments = Array.Empty<GameObject>();

        [Tooltip("Only for the module with the weak spot.")]
        [SerializeField] private WeakModuleMarker _weakMarker;

        private LevelAnchors _anchors;
        private MaterialPropertyBlock _flashProperties;
        private Action _onDestroyFinished;
        private Vector3 _kick;
        private float _headYaw;
        private float _bankAngle;
        private float _flashTime;
        private float _squashTime;
        private float _popTime;
        private float _hopTime;
        private int _index;
        private bool _isPopping;

        public int VisibleSegmentCount { get; private set; }

        [Inject]
        private void Construct(LevelAnchors anchors)
        {
            _anchors = anchors;
        }

        public void ResetView(int index)
        {
            _index = index;
            _kick = Vector3.zero;
            _flashTime = 0f;
            _squashTime = 0f;
            _popTime = 0f;
            _hopTime = 0f;
            _bankAngle = 0f;
            _isPopping = false;
            _onDestroyFinished = null;
            _scalePivot.localScale = Vector3.one;
            ApplyFlash(0f);
            SetTargeted(false);
            ShowSegments(_segments.Length);

            if (_weakMarker != null)
                _weakMarker.gameObject.SetActive(true);
        }

        public void SetPose(RoutePose pose, float turn)
        {
            transform.SetPositionAndRotation(pose.Position, Quaternion.identity);
            _bankAngle = Mathf.Clamp(-turn * Mathf.Rad2Deg, -MaxBankAngle, MaxBankAngle);
            _bodyPivot.localRotation = Quaternion.LookRotation(pose.Forward, Vector3.up) * Quaternion.Euler(0f, 0f, _bankAngle);

            float turretYaw = GetYaw(_anchors.TurretPosition - pose.Position);
            float cameraYaw = GetYaw(new Vector3(0f, 0f, _anchors.CameraPosition.z));
            _headYaw = Mathf.LerpAngle(turretYaw, cameraYaw, LookAtCameraWeight);
            Quaternion headRotation = Quaternion.Euler(0f, _headYaw, 0f);
            Quaternion bodyTilt = Quaternion.FromToRotation(Vector3.up, _bodyPivot.localRotation * Vector3.up);
            _headPivot.localRotation = headRotation;
            _healthPivot.localRotation = bodyTilt * headRotation;

            if (_weakMarker != null)
                _weakMarker.SetDistance(Vector3.Distance(_anchors.TurretPosition, pose.Position));
        }

        public void SetInTunnel(bool isInTunnel)
        {
            if (_weakMarker != null && _weakMarker.gameObject.activeSelf == isInTunnel)
                _weakMarker.gameObject.SetActive(!isInTunnel);
        }

        public void SetTargeted(bool isTargeted)
        {
            foreach (GameObject outline in _outlines)
            {
                if (outline.activeSelf != isTargeted)
                    outline.SetActive(isTargeted);
            }
        }

        public void PlayHit(Vector3 direction, int hitPoints, int maxHitPoints)
        {
            _kick = direction * KickDistance;
            _flashTime = FlashDuration;
            _squashTime = SquashDuration;
            ShowSegments(Mathf.CeilToInt((float)(_segments.Length * hitPoints) / maxHitPoints));
        }

        public void PlayDestroy(Action onFinished)
        {
            _isPopping = true;
            _popTime = 0f;
            _onDestroyFinished = onFinished;
            SetTargeted(false);

            if (_weakMarker != null)
                _weakMarker.gameObject.SetActive(false);
        }

        public void PlayHop()
        {
            _hopTime = HopDuration;
        }

        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            _kick *= Mathf.Exp(-KickDecay * deltaTime);
            _squashTime = Mathf.Max(0f, _squashTime - deltaTime);
            _hopTime = Mathf.Max(0f, _hopTime - deltaTime);

            if (_flashTime > 0f)
            {
                _flashTime = Mathf.Max(0f, _flashTime - deltaTime);
                ApplyFlash(_flashTime / FlashDuration * FlashStrength);
            }

            float hover = HoverHeight + Mathf.Sin(Time.time * HoverSpeed - _index * HoverPhase) * HoverAmplitude;
            float hop = Mathf.Abs(Mathf.Sin((1f - _hopTime / HopDuration) * 3f * Mathf.PI)) * HopHeight;
            _scalePivot.localPosition = _kick + Vector3.up * (hover + (_hopTime > 0f ? hop : 0f));

            float squash = Mathf.Sin(_squashTime / SquashDuration * Mathf.PI) * SquashStrength;
            float scale = 1f;
            if (_weakMarker != null && !_isPopping)
                scale = _weakMarker.PulseScale;

            if (_isPopping)
            {
                _popTime += deltaTime;
                scale = 1f + Mathf.Clamp01(_popTime / PopDuration) * PopGrowth;
            }

            _scalePivot.localScale = new Vector3(1f + squash * 0.6f, 1f - squash, 1f + squash * 0.6f) * scale;

            if (_isPopping && _popTime >= PopDuration)
            {
                _isPopping = false;
                _onDestroyFinished.Invoke();
            }
        }

        private void ShowSegments(int count)
        {
            VisibleSegmentCount = count;
            for (int index = 0; index < _segments.Length; index++)
                _segments[index].SetActive(index < count);
        }

        private void ApplyFlash(float strength)
        {
            _flashProperties ??= new MaterialPropertyBlock();
            _flashProperties.SetColor(EmissionColorId, Color.white * strength);

            foreach (Renderer flashRenderer in _flashRenderers)
                flashRenderer.SetPropertyBlock(strength > 0f ? _flashProperties : null);
        }

        private static float GetYaw(Vector3 direction)
        {
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }
    }
}
