using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceDefence.LevelCamera
{
    [RequireComponent(typeof(Camera))]
    public sealed class LevelCameraView : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        [Tooltip("Vertical field of view that is enough for screens up to 1:2, degrees.")]
        [SerializeField] private float _minVerticalFov = 49f;

        [Tooltip("Tangent of half the horizontal field of view that must always stay visible.")]
        [SerializeField] private float _horizontalHalfTangent = 0.22786f;
        [SerializeField, Min(0f)] private float _shakeAmplitude = 0.22f;
        [SerializeField, Min(0.01f)] private float _shakeDuration = 0.28f;

        private Vector3 _origin;
        private float _appliedAspect;
        private float _shakeTime;

        public Camera Camera => _camera;

        public void Shake()
        {
            _shakeTime = _shakeDuration;
        }

        private void Awake()
        {
            _origin = transform.position;
        }

        private void LateUpdate()
        {
            if (!Mathf.Approximately(_appliedAspect, _camera.aspect))
                FitAspect();

            _shakeTime = Mathf.Max(0f, _shakeTime - Time.deltaTime);
            float strength = _shakeTime / _shakeDuration * _shakeAmplitude * 0.5f;
            Vector3 offset = new Vector3(Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f), Random.Range(-1f, 1f));
            transform.position = _origin + offset * strength;
        }

        private void FitAspect()
        {
            _appliedAspect = _camera.aspect;
            float requiredFov = 2f * Mathf.Atan(_horizontalHalfTangent / _appliedAspect) * Mathf.Rad2Deg;
            _camera.fieldOfView = Mathf.Max(_minVerticalFov, requiredFov);
        }
    }
}
