using UnityEngine;

namespace SpaceDefence.Chain
{
    public sealed class WeakModuleMarker : MonoBehaviour
    {
        private const float PulseSpeed = 5f;
        private const float PulseAmplitude = 0.045f;
        private const float RingPulseAmplitude = 0.14f;
        private const float OrbitSpeed = 150f;
        private const float ArrowBounceSpeed = 3.4f;
        private const float ArrowBounceHeight = 0.3f;
        private const float ArrowSpinSpeed = 115f;
        private const float NearDistance = 8f;
        private const float FarDistance = 28f;
        private const float FarScale = 1.6f;

        [SerializeField] private Transform _orbit;
        [SerializeField] private Transform _arrow;
        [SerializeField] private Transform _groundRing;
        [SerializeField] private float _arrowHeight = 2.05f;

        private float _distanceScale = 1f;

        public float PulseScale => 1f + Mathf.Sin(Time.time * PulseSpeed) * PulseAmplitude;

        public void SetDistance(float distance)
        {
            _distanceScale = Mathf.Lerp(1f, FarScale, Mathf.InverseLerp(NearDistance, FarDistance, distance));
        }

        private void Update()
        {
            float time = Time.time;
            _orbit.localRotation = Quaternion.Euler(0f, time * OrbitSpeed, 0f);

            float bounce = Mathf.Abs(Mathf.Sin(time * ArrowBounceSpeed)) * ArrowBounceHeight;
            _arrow.localPosition = Vector3.up * (_arrowHeight + 0.3f * _distanceScale + bounce);
            _arrow.localRotation = Quaternion.Euler(0f, time * ArrowSpinSpeed, 0f);
            _arrow.localScale = Vector3.one * _distanceScale;
            _groundRing.localScale = Vector3.one * (_distanceScale * (1f + Mathf.Sin(time * PulseSpeed) * RingPulseAmplitude));
        }
    }
}
