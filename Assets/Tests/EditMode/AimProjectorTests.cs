using SpaceDefence.Turret;
using NUnit.Framework;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class AimProjectorTests
    {
        private const float PlaneHeight = 0.5f;
        private const float MinPitch = 8f;

        private static readonly Vector3 CameraPosition = new Vector3(0f, 9.6f, -14.6f);

        [Test]
        public void GroundTouch_ReturnsTouchedPoint()
        {
            Vector3 target = new Vector3(3f, PlaneHeight, 8f);
            Vector3 point = AimProjector.GetAimPoint(new Ray(CameraPosition, target - CameraPosition), PlaneHeight, MinPitch);

            Assert.AreEqual(target.x, point.x, 0.001f);
            Assert.AreEqual(target.z, point.z, 0.001f);
        }

        [Test]
        public void SkyTouch_StaysInFrontOfTurret()
        {
            Vector3 point = AimProjector.GetAimPoint(new Ray(CameraPosition, new Vector3(0.2f, 0.5f, 1f)), PlaneHeight, MinPitch);

            Assert.Greater(point.z, 40f);
            Assert.Greater(point.x, 0f);
        }
    }
}
