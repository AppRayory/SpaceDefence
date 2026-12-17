using SpaceDefence.Events;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Turret
{
    public sealed class TurretView : MonoBehaviour
    {
        private const float RecoilDistance = 0.2f;
        private const float RecoilDuration = 0.14f;

        [SerializeField] private Transform _yawPivot;
        [SerializeField] private Transform _barrelPivot;
        [SerializeField] private GameObject _muzzleGlow;

        private ITurretService _turret;
        private IEventsService _events;
        private Vector3 _barrelOrigin;
        private float _recoilTime;

        [Inject]
        private void Construct(ITurretService turret, IEventsService events)
        {
            _turret = turret;
            _events = events;
            _barrelOrigin = _barrelPivot.localPosition;
            _events.AddListener<OnShotFiredGameEvent>(OnShotFired);
        }

        private void OnDestroy()
        {
            _events?.RemoveListener<OnShotFiredGameEvent>(OnShotFired);
        }

        private void LateUpdate()
        {
            _recoilTime = Mathf.Max(0f, _recoilTime - Time.deltaTime);
            float recoil = _recoilTime / RecoilDuration;
            _yawPivot.rotation = Quaternion.LookRotation(_turret.AimDirection, Vector3.up);
            _barrelPivot.localPosition = _barrelOrigin + Vector3.back * (recoil * RecoilDistance);

            bool isGlowing = recoil > 0.4f;
            if (_muzzleGlow.activeSelf != isGlowing)
                _muzzleGlow.SetActive(isGlowing);
        }

        private void OnShotFired(OnShotFiredGameEvent message)
        {
            _recoilTime = RecoilDuration;
        }
    }
}
