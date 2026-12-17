using System.Collections.Generic;
using NUnit.Framework;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Events;
using SpaceDefence.Turret;
using UnityEditor;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class TurretServiceTests
    {
        private readonly List<int> _firedBarrels = new List<int>();
        private LevelTestWorld _world;
        private GameObject _cameraObject;
        private TurretConfig _config;
        private LevelAnchors _anchors;
        private RecordingProjectileService _projectiles;
        private TurretService _turret;

        [SetUp]
        public void SetUp()
        {
            _firedBarrels.Clear();
            _world = new LevelTestWorld();
            _cameraObject = new GameObject("Camera");
            _cameraObject.transform.SetPositionAndRotation(new Vector3(1f, 20f, 5f), Quaternion.Euler(89f, 0f, 0f));
            _config = AssetDatabase.LoadAssetAtPath<TurretConfig>($"Assets/Configs/{TurretConfig.CONFIG_NAME}.asset");
            _anchors = new LevelAnchors(new Vector3(1f, 0f, -5.6f), _cameraObject.transform.position, new[] { -0.24f, 0.24f });
            _projectiles = new RecordingProjectileService();
            Camera camera = _cameraObject.AddComponent<Camera>();
            FakeLevelInputService input = new FakeLevelInputService { ScreenPosition = camera.pixelRect.center };
            AimProjector aimProjector = new AimProjector(camera, _config);
            _turret = new TurretService(_config, _anchors, aimProjector, input, _projectiles, _world.HitResolver, _world.Events);
            _world.Events.AddListener<OnShotFiredGameEvent>(OnShotFired);
            input.Hold();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Dispose();
            Object.DestroyImmediate(_cameraObject);
        }

        [Test]
        public void Shots_LeaveBarrelsInTurn()
        {
            FireShots(4);

            CollectionAssert.AreEqual(new[] { 0, 1, 0, 1 }, _firedBarrels);
            for (int shot = 0; shot < 4; shot++)
            {
                float side = _projectiles.MuzzlePositions[shot].x - _anchors.TurretPosition.x;
                Assert.AreEqual(_anchors.BarrelOffsets[_firedBarrels[shot]], side, 0.01f);
            }
        }

        [Test]
        public void Shots_FromBothBarrelsMeetOnAimLine()
        {
            FireShots(2);

            for (int shot = 0; shot < 2; shot++)
            {
                Vector3 aimPosition = _anchors.TurretPosition + _turret.AimDirection * _turret.AimLength;
                Vector3 toAim = aimPosition - _projectiles.MuzzlePositions[shot];
                Assert.Less(Vector3.Cross(toAim, _projectiles.Directions[shot]).magnitude, 0.01f);
            }
        }

        [Test]
        public void ResetFire_StartsFromFirstBarrel()
        {
            FireShots(1);

            _turret.ResetFire();
            FireShots(1);

            CollectionAssert.AreEqual(new[] { 0, 0 }, _firedBarrels);
        }

        private void FireShots(int count)
        {
            for (int shot = 0; shot < count; shot++)
                _turret.OnUpdate(_config.FireInterval + 0.001f);
        }

        private void OnShotFired(OnShotFiredGameEvent message)
        {
            _firedBarrels.Add(message.BarrelIndex);
        }
    }
}
