using SpaceDefence.Chain;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public sealed class ProjectileInstance : MonoBehaviour
    {
        private const float HeightBlendDistance = 1.4f;

        [SerializeField] private TrailRenderer _trail;

        private ProjectileLaunchData _launchData;
        private float _travelledDistance;
        private float _trailWidth;

        public ProjectileLaunchData LaunchData => _launchData;
        public Vector3 GroundPosition => _launchData.StartPosition + _launchData.Direction * _travelledDistance;
        public bool IsOutOfRange => _travelledDistance >= _launchData.Setup.MaxDistance;
        public int PiercesLeft { get; private set; }
        public int RicochetsLeft { get; private set; }
        public ModuleInstance IgnoredModule { get; private set; }

        public void Launch(ProjectileLaunchData launchData, int pierces, int ricochets, float scale)
        {
            if (_trailWidth <= 0f)
                _trailWidth = _trail.widthMultiplier;

            _launchData = launchData;
            _travelledDistance = 0f;
            PiercesLeft = pierces;
            RicochetsLeft = ricochets;
            IgnoredModule = null;
            transform.localScale = Vector3.one * scale;
            _trail.widthMultiplier = _trailWidth * scale;
            ApplyPosition();
            gameObject.SetActive(true);
            _trail.Clear();
        }

        public void Advance(float deltaTime)
        {
            _travelledDistance += _launchData.Setup.Speed * deltaTime;
            ApplyPosition();
        }

        public void Pierce(ModuleInstance module)
        {
            PiercesLeft--;
            IgnoredModule = module;
        }

        public void Ricochet(ModuleInstance module, Vector3 groundPosition, Vector3 direction)
        {
            RicochetsLeft--;
            IgnoredModule = module;
            float height = transform.position.y;
            _launchData = new ProjectileLaunchData(_launchData.Setup, groundPosition, direction, height, _launchData.IsPowerShot);
            _travelledDistance = 0f;
            ApplyPosition();
        }

        private void ApplyPosition()
        {
            float height = Mathf.Lerp(_launchData.StartHeight, _launchData.Setup.FlightHeight, _travelledDistance / HeightBlendDistance);
            transform.position = GroundPosition + Vector3.up * height;
        }
    }
}
