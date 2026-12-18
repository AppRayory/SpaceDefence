using System.Collections.Generic;
using NUnit.Framework;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Environment;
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
            _turret = new TurretService(_config, _world.UpgradesConfig, _anchors, aimProjector, input, _projectiles, _world.HitResolver, _world.ObstacleResolver, _world.Upgrades, _world.Events);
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
        public void AimLine_StopsAtObstacle()
        {
            _world.Chain.DespawnAll();
            _turret.OnUpdate(0.01f);
            Assert.IsFalse(_turret.HasAimContact);
            Assert.AreEqual(_config.AimLineMaxLength, _turret.AimLength, 0.001f);

            GameObject obstacleObject = new GameObject("Obstacle");
            ObstacleView obstacle = obstacleObject.AddComponent<ObstacleView>();
            obstacleObject.transform.position = _anchors.TurretPosition + _turret.AimDirection * 6f;
            _world.Obstacles.Add(obstacle);
            _turret.OnUpdate(0.01f);
            bool hasContact = _turret.HasAimContact;
            float expectedLength = 6f - obstacle.HitRadius;
            Object.DestroyImmediate(obstacleObject);

            Assert.IsTrue(hasContact);
            Assert.AreEqual(expectedLength, _turret.AimLength, 0.01f);
        }

        [Test]
        public void ResetFire_StartsFromFirstBarrel()
        {
            FireShots(1);

            _turret.ResetFire();
            FireShots(1);

            CollectionAssert.AreEqual(new[] { 0, 0 }, _firedBarrels);
        }

        [Test]
        public void SpreadShot_FiresFanOfThreeBolts()
        {
            _world.Upgrades.Apply(UpgradeId.SpreadShot);

            FireShots(1);

            Assert.AreEqual(3, _projectiles.Directions.Count);
            float angle = Vector3.Angle(_projectiles.Directions[1], _projectiles.Directions[2]);
            Assert.AreEqual(_world.UpgradesConfig.SpreadAngle * 2f, angle, 0.1f);
        }

        [Test]
        public void Overcharge_MakesEverySixthShotPowerShot()
        {
            _world.Upgrades.Apply(UpgradeId.Overcharge);

            FireShots(12);

            for (int shot = 0; shot < 12; shot++)
                Assert.AreEqual((shot + 1) % 6 == 0, _projectiles.PowerShots[shot]);
        }

        [Test]
        public void RapidFire_ShortensFireInterval()
        {
            _world.Upgrades.Apply(UpgradeId.RapidFire);

            for (int frame = 0; frame < 90; frame++)
                _turret.OnUpdate(0.01f);

            Assert.AreEqual(6, _projectiles.Directions.Count);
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
