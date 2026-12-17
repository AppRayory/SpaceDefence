using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Core
{
    public sealed class LevelAnchors
    {
        public Vector3 TurretPosition { get; }
        public Vector3 CameraPosition { get; }
        public IReadOnlyList<float> BarrelOffsets { get; }

        public LevelAnchors(Vector3 turretPosition, Vector3 cameraPosition, IReadOnlyList<float> barrelOffsets)
        {
            TurretPosition = new Vector3(turretPosition.x, 0f, turretPosition.z);
            CameraPosition = cameraPosition;
            BarrelOffsets = barrelOffsets;
        }
    }
}
