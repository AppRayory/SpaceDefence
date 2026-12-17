using System;
using SpaceDefence.Events;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Turret
{
    public sealed class TurretView : MonoBehaviour
    {
        [SerializeField] private Transform _yawPivot;

        [Tooltip("Barrels fire in this order. Shots leave from where each barrel stands.")]
        [SerializeField] private TurretBarrelView[] _barrels = Array.Empty<TurretBarrelView>();

        private ITurretService _turret;
        private IEventsService _events;

        [Inject]
        private void Construct(ITurretService turret, IEventsService events)
        {
            _turret = turret;
            _events = events;
            _events.AddListener<OnShotFiredGameEvent>(OnShotFired);
        }

        public float[] GetBarrelOffsets()
        {
            float[] offsets = new float[_barrels.Length];
            for (int index = 0; index < offsets.Length; index++)
                offsets[index] = _barrels[index].transform.localPosition.x;

            return offsets;
        }

        private void OnDestroy()
        {
            _events.RemoveListener<OnShotFiredGameEvent>(OnShotFired);
        }

        private void LateUpdate()
        {
            _yawPivot.rotation = Quaternion.LookRotation(_turret.AimDirection, Vector3.up);
        }

        private void OnShotFired(OnShotFiredGameEvent message)
        {
            _barrels[message.BarrelIndex].PlayShot();
        }
    }
}
