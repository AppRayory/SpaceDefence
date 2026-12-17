using SpaceDefence.GameStates;
using NUnit.Framework;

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
        public void LastModuleDestroyedAtReactor_IsVictory()
        {
            _world.Damage(3, 16);
            foreach (int index in new[] { 0, 1, 2, 4, 5 })
                _world.Damage(index, 22);

            _world.MoveLeadTo(_world.Route.ReactorDistance + 0.1f);
            _world.Damage(6, 22);
            _world.Outcome.OnUpdate(0.016f);
            _world.Outcome.OnUpdate(0.016f);

            Assert.IsTrue(_world.Outcome.IsVictory);
            Assert.AreEqual(1, _world.GameStates.SwitchCount);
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
    }
}
