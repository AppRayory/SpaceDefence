using NUnit.Framework;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.GameStates;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class LevelOutcomeTests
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
        public void ModuleAtReactor_IsDefeat()
        {
            _world.MoveLeadTo(_world.Route.ReactorDistance - 0.01f);
            _world.Outcome.OnUpdate(0.016f);
            Assert.IsFalse(_world.Outcome.IsFinished);

            _world.MoveLeadTo(_world.Route.ReactorDistance + 0.01f);
            _world.Outcome.OnUpdate(0.016f);

            Assert.IsTrue(_world.Outcome.IsFinished);
            Assert.IsFalse(_world.Outcome.IsVictory);
            Assert.AreEqual(GameStateTypes.LevelResultState, _world.GameStates.CurrentState);
        }

        [Test]
        public void FirstWaveDestroyed_OpensUpgradeChoiceOnce()
        {
            DestroyAllExceptLast();
            _world.Damage(6, 22);
            _world.Updater.SetRunning(true);

            _world.Updater.Advance(0.05f);
            _world.Updater.Advance(0.05f);

            Assert.IsFalse(_world.Outcome.IsVictory);
            Assert.AreEqual(GameStateTypes.UpgradeState, _world.GameStates.CurrentState);
            Assert.AreEqual(1, _world.GameStates.SwitchCount);
        }

        [Test]
        public void LastWaveDestroyed_IsVictoryOnce()
        {
            _world.StartWave(_world.LevelConfig.Waves.Count - 1);
            _world.DestroyAll();
            _world.Updater.SetRunning(true);

            _world.Updater.Advance(0.05f);
            _world.Updater.Advance(0.05f);

            Assert.IsTrue(_world.Outcome.IsVictory);
            Assert.AreEqual(GameStateTypes.LevelResultState, _world.GameStates.CurrentState);
            Assert.AreEqual(1, _world.GameStates.SwitchCount);
        }

        [Test]
        public void ReactorShield_DestroysLeadInsteadOfDefeat()
        {
            _world.Upgrades.Apply(UpgradeId.ReactorShield);
            _world.Upgrades.RefillShield();
            int aliveCount = _world.Chain.AliveModules.Count;

            _world.MoveLeadTo(_world.Route.ReactorDistance + 0.01f);
            _world.Outcome.OnUpdate(0.016f);

            Assert.IsFalse(_world.Outcome.IsFinished);
            Assert.AreEqual(aliveCount - 1, _world.Chain.AliveModules.Count);
            Assert.AreEqual(0, _world.Upgrades.ShieldCharges);
        }

        [TestCase(true, TestName = "Last module")]
        [TestCase(false, TestName = "Head with followers")]
        public void ModuleShotInFrameOfArrival_IsDefeat(bool isLastModule)
        {
            if (isLastModule)
                DestroyAllExceptLast();

            ModuleInstance lead = _world.Chain.AliveModules[0];
            _world.MoveLeadTo(_world.Route.ReactorDistance - 0.01f);
            _world.Damage(lead.Index, 21);
            _world.Projectiles.Spawn(ProjectileType.Plasma, lead.Position + Vector3.back, Vector3.forward, false);
            _world.Updater.SetRunning(true);

            _world.Updater.Advance(0.05f);

            Assert.IsTrue(_world.Outcome.IsFinished);
            Assert.IsFalse(_world.Outcome.IsVictory);
        }

        [Test]
        public void ResetLevel_StopsSoundsOfPreviousRun()
        {
            _world.Core.ResetLevel();

            Assert.AreEqual(1, _world.Audio.StopCount);
        }

        [Test]
        public void DestroyedHead_DoesNotCountForDefeat()
        {
            float headDistance = _world.Chain.LeadDistance;
            _world.Damage(0, 22);

            Assert.AreEqual(headDistance - _world.LevelConfig.ModuleSpacing, _world.Chain.LeadDistance, 0.0001f);

            _world.MoveLeadTo(_world.Route.ReactorDistance - 0.5f);
            _world.Outcome.OnUpdate(0.016f);

            Assert.IsFalse(_world.Outcome.IsFinished);
        }

        private void DestroyAllExceptLast()
        {
            _world.Damage(3, 16);
            foreach (int index in new[] { 0, 1, 2, 4, 5 })
                _world.Damage(index, 22);
        }
    }
}
