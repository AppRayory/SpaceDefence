using System.Collections.Generic;
using NUnit.Framework;
using SpaceDefence.GameStates;
using UnityEngine;
using UnityEngine.TestTools;

namespace SpaceDefence.Tests
{
    public sealed class GameStatesServiceTests
    {
        private GameStatesService _service;
        private RecordingState _play;
        private RecordingState _result;

        [SetUp]
        public void SetUp()
        {
            _service = new GameStatesService();
            _play = new RecordingState(GameStateTypes.PlayLevelState, GameStateTypes.LevelResultState);
            _result = new RecordingState(GameStateTypes.LevelResultState, GameStateTypes.ChainSpawnState);
            _service.RegisterStates(new List<IGameState> { _play, _result });
            _service.SetDefaultState(GameStateTypes.PlayLevelState);
        }

        [Test]
        public void AllowedSwitch_FinishesOldStateAndStartsNewOne()
        {
            Assert.IsTrue(_service.SwitchState(GameStateTypes.LevelResultState));

            Assert.AreEqual(1, _play.FinishedCount);
            Assert.AreEqual(1, _result.StartedCount);
            Assert.AreEqual(GameStateTypes.LevelResultState, _service.CurrentState);
        }

        [Test]
        public void ForbiddenSwitch_KeepsCurrentState()
        {
            LogAssert.Expect(LogType.Error, "GameStatesService: transition PlayLevelState -> ChainSpawnState is not allowed.");

            Assert.IsFalse(_service.SwitchState(GameStateTypes.ChainSpawnState));
            Assert.AreEqual(0, _play.FinishedCount);
            Assert.AreEqual(GameStateTypes.PlayLevelState, _service.CurrentState);
        }

        [Test]
        public void Unregister_DoesNotFinishStateOfDestroyedScene()
        {
            _service.UnregisterStates(GameStateTypes.PlayLevelState, GameStateTypes.LevelResultState);

            Assert.AreEqual(0, _play.FinishedCount);
        }
    }
}
