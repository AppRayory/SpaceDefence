using System.Linq;
using NUnit.Framework;
using SpaceDefence.Chain;
using SpaceDefence.Events;

namespace SpaceDefence.Tests
{
    public sealed class ChainDamageTests
    {
        private const int WeakIndex = 3;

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
        public void LeadExplosionAtReactor_LeavesOtherModulesUnharmed()
        {
            int explosionCount = 0;
            _world.Events.AddListener<OnModuleExplodedGameEvent>(_ => explosionCount++);

            _world.Chain.ExplodeLead();

            CollectionAssert.AreEqual(new[] { 0, 22, 22, 16, 22, 22, 22 }, _world.Chain.Modules.Select(module => module.HitPoints));
            CollectionAssert.AreEqual(new[] { 0 }, _world.DestroyedIndices);
            Assert.AreEqual(1, explosionCount);
        }

        [Test]
        public void WeakModuleDeath_DamagesOnlyNeighbours()
        {
            _world.Damage(WeakIndex, 16);

            CollectionAssert.AreEqual(new[] { 22, 22, 11, 0, 11, 22, 22 }, _world.Chain.Modules.Select(module => module.HitPoints));
            CollectionAssert.AreEqual(new[] { WeakIndex }, _world.DestroyedIndices);
        }

        [Test]
        public void WeakModuleDeath_KillsDamagedNeighbourOnce()
        {
            _world.Damage(2, 11);
            _world.Damage(WeakIndex, 16);

            CollectionAssert.AreEqual(new[] { 3, 2 }, _world.DestroyedIndices);
            CollectionAssert.AreEqual(new[] { 0, 1, 4, 5, 6 }, _world.Chain.AliveModules.Select(module => module.Index));
        }

        [Test]
        public void WeakModuleDeath_DoesNotJumpOverGap()
        {
            _world.Damage(2, 22);
            _world.Damage(WeakIndex, 16);

            Assert.AreEqual(22, _world.Chain.Modules[1].HitPoints);
            Assert.AreEqual(11, _world.Chain.Modules[4].HitPoints);
        }

        [Test]
        public void RegularModuleDeath_DoesNotDamageNeighbours()
        {
            _world.Damage(1, 22);

            Assert.AreEqual(22, _world.Chain.Modules[0].HitPoints);
            Assert.AreEqual(22, _world.Chain.Modules[2].HitPoints);
        }

        [Test]
        public void StaleSpawnVersion_IsIgnored()
        {
            ModuleInstance module = _world.Chain.Modules[0];
            int staleVersion = module.SpawnVersion;
            _world.Chain.DespawnAll();
            _world.Chain.SpawnChain();

            _world.Chain.ApplyDamage(module, staleVersion, 5, UnityEngine.Vector3.forward);

            Assert.AreEqual(22, module.HitPoints);
        }

        [Test]
        public void Restart_ReturnsSameStateWithoutNewInstances()
        {
            int instanceCount = _world.ModulesRoot.childCount;

            for (int restart = 0; restart < 20; restart++)
            {
                _world.Damage(WeakIndex, 16);
                _world.Damage(0, 5);
                _world.Chain.DespawnAll();
                _world.Chain.SpawnChain();
            }

            Assert.AreEqual(instanceCount, _world.ModulesRoot.childCount);
            CollectionAssert.AreEqual(new[] { 22, 22, 22, 16, 22, 22, 22 }, _world.Chain.Modules.Select(module => module.HitPoints));
            Assert.AreEqual(_world.LevelConfig.SpawnHeadDistance, _world.Chain.LeadDistance, 0.0001f);
        }

        [Test]
        public void Entry_RollsOutOfTunnelAndWaitsAtStart()
        {
            _world.Chain.DespawnAll();
            _world.Chain.SpawnChain();

            Assert.IsTrue(_world.Chain.Modules.All(module => _world.Chain.IsInTunnel(module)));

            for (int frame = 0; frame < 600; frame++)
                _world.Chain.OnUpdate(0.016f);

            Assert.AreEqual(_world.LevelConfig.StartHeadDistance, _world.Chain.LeadDistance, 0.0001f);
            Assert.IsFalse(_world.Chain.Modules.Any(module => _world.Chain.IsInTunnel(module)));
        }

        [TestCase(0, 5)]
        [TestCase(4, 5)]
        [TestCase(5, 4)]
        [TestCase(21, 1)]
        [TestCase(22, 0)]
        public void HealthSegments_FollowHitPoints(int damage, int expectedSegments)
        {
            if (damage > 0)
                _world.Damage(0, damage);

            Assert.AreEqual(expectedSegments, _world.Chain.Modules[0].View.VisibleSegmentCount);
        }
    }
}
