using UnityEngine;

namespace SpaceDefence.Turret
{
    public sealed class TurretBarrelView : MonoBehaviour
    {
        private const float RecoilDistance = 0.34f;
        private const float RecoilDuration = 0.3f;
        private const float GlowThreshold = 0.7f;

        [SerializeField] private GameObject _muzzleGlow;

        private Vector3 _origin;
        private float _recoilTime;

        public void PlayShot()
        {
            _recoilTime = RecoilDuration;
        }

        private void Awake()
        {
            _origin = transform.localPosition;
        }

        private void LateUpdate()
        {
            _recoilTime = Mathf.Max(0f, _recoilTime - Time.deltaTime);
            float recoil = _recoilTime / RecoilDuration;
            transform.localPosition = _origin + Vector3.back * (Mathf.SmoothStep(0f, 1f, recoil) * RecoilDistance);

            bool isGlowing = recoil > GlowThreshold;
            if (_muzzleGlow.activeSelf != isGlowing)
                _muzzleGlow.SetActive(isGlowing);
        }
    }
}
