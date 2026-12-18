using UnityEngine;

namespace SpaceDefence.Turret
{
    public interface ITurretService
    {
        bool IsActive { get; }
        bool IsFiring { get; }
        bool HasAimContact { get; }
        Vector3 AimDirection { get; }
        float AimLength { get; }

        void SetActive(bool isActive);

        void AimAt(Vector3 worldPosition);

        void ResetFire();
    }
}
