using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Projectiles;
using NUnit.Framework;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class ProjectileTests
    {
        private LevelTestWorld _world;

        [SetUp]
        public void SetUp()
        {
            _world = new LevelTestWorld();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Dispose();
        }

        [Test]
        public void HitResolver_PicksNearestModuleOnLine()
        {
            Vector3 first = _world.Chain.Modules[0].Position;
            Vector3 second = _world.Chain.Modules[1].Position;
            Vector3 direction = (second - first).normalized;

            Assert.IsTrue(_world.HitResolver.TryFindFirst(first - direction * 3f, second + direction * 3f, out ModuleHit fromHead));
            Assert.AreEqual(0, fromHead.Module.Index);

            Assert.IsTrue(_world.HitResolver.TryFindFirst(second + direction * 0.5f, first - direction * 3f, out ModuleHit fromTail));
            Assert.AreEqual(1, fromTail.Module.Index);
        }

        [Test]
        public void Projectile_DamagesOneModuleAndReturnsToPool()
        {
            ModuleInstance head = _world.Chain.Modules[0];
            int instanceCount = _world.ProjectilesRoot.childCount;
            _world.Projectiles.Spawn(ProjectileType.Plasma, head.Position + Vector3.back * 3f, Vector3.forward);

            for (int frame = 0; frame < 30; frame++)
                _world.Projectiles.OnUpdate(0.05f);

            Assert.AreEqual(21, head.HitPoints);
            for (int index = 1; index < _world.Chain.Modules.Count; index++)
                Assert.AreEqual(_world.Chain.Modules[index].Setup.MaxHitPoints, _world.Chain.Modules[index].HitPoints);

            Assert.AreEqual(0, _world.Projectiles.ActiveCount);
            foreach (Transform projectile in _world.ProjectilesRoot)
                Assert.IsFalse(projectile.gameObject.activeSelf);

            for (int shot = 0; shot < instanceCount; shot++)
                _world.Projectiles.Spawn(ProjectileType.Plasma, head.Position, Vector3.forward);

            Assert.AreEqual(instanceCount, _world.ProjectilesRoot.childCount);
        }

        [Test]
        public void Projectile_FliesThroughGapOfDestroyedModule()
        {
            ModuleInstance head = _world.Chain.Modules[0];
            ModuleInstance next = _world.Chain.Modules[1];
            Vector3 direction = (next.Position - head.Position).normalized;
            _world.Damage(0, 22);
            _world.Projectiles.Spawn(ProjectileType.Plasma, head.Position - direction * 2f, direction);

            for (int frame = 0; frame < 10; frame++)
                _world.Projectiles.OnUpdate(0.016f);

            Assert.AreEqual(21, next.HitPoints);
            Assert.AreEqual(0, _world.Projectiles.ActiveCount);
        }

        [TestCase(1)]
        [TestCase(3)]
        [TestCase(6)]
        public void GrazingShotAtMovingModule_DoesNotDependOnFrameRate(int stepCount)
        {
            const float Duration = 0.05f;
            ModuleInstance head = _world.Chain.Modules[0];
            _world.MoveLeadTo(47.45f);
            _world.Projectiles.Spawn(
                ProjectileType.Plasma,
                new Vector3(1.83138f, 0f, 4.31521f),
                Quaternion.Euler(0f, 4.793f, 0f) * Vector3.forward);

            for (int step = 0; step < stepCount; step++)
            {
                _world.Chain.OnUpdate(Duration / stepCount);
                _world.Projectiles.OnUpdate(Duration / stepCount);
            }

            Assert.AreEqual(22, head.HitPoints);
        }
    }
}
