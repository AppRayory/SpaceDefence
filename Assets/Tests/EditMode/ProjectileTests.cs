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
            Assert.AreEqual(0, _world.Projectiles.ActiveCount);
            Assert.AreEqual(instanceCount, _world.ProjectilesRoot.childCount);
        }

        [Test]
        public void Projectile_FliesThroughGapOfDestroyedModule()
        {
            ModuleInstance head = _world.Chain.Modules[0];
            _world.Damage(0, 22);
            _world.Projectiles.Spawn(ProjectileType.Plasma, head.Position + Vector3.back * 1f, Vector3.forward);

            _world.Projectiles.OnUpdate(0.05f);

            Assert.AreEqual(1, _world.Projectiles.ActiveCount);
        }
    }
}
