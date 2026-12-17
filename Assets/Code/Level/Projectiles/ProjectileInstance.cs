using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public sealed class ProjectileInstance : MonoBehaviour
    {
        private const float HeightBlendDistance = 1.4f;

        [SerializeField] private TrailRenderer _trail;

        private ProjectileLaunchData _launchData;
        private float _travelledDistance;

        public ProjectileLaunchData LaunchData => _launchData;
        public Vector3 GroundPosition => _launchData.StartPosition + _launchData.Direction * _travelledDistance;
        public bool IsOutOfRange => _travelledDistance >= _launchData.Setup.MaxDistance;

        public void Launch(ProjectileLaunchData launchData)
        {
            _launchData = launchData;
            _travelledDistance = 0f;
            ApplyPosition();
            gameObject.SetActive(true);
            _trail.Clear();
        }

        public void Advance(float deltaTime)
        {
            _travelledDistance += _launchData.Setup.Speed * deltaTime;
            ApplyPosition();
        }

        private void ApplyPosition()
        {
            float height = Mathf.Lerp(_launchData.Setup.StartHeight, _launchData.Setup.FlightHeight, _travelledDistance / HeightBlendDistance);
            transform.position = GroundPosition + Vector3.up * height;
        }
    }
}
