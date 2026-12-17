using NUnit.Framework;
using SpaceDefence.Updater;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class UpdaterServiceTests
    {
        private GameObject _root;
        private UpdaterService _updater;
        private RecordingUpdatable _updatable;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Updater");
            _updater = _root.AddComponent<UpdaterService>();
            _updatable = new RecordingUpdatable();
            _updater.Register(_updatable);
            _updater.SetRunning(true);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [TestCase(0.016f, 1)]
        [TestCase(0.05f, 1)]
        [TestCase(0.07f, 2)]
        [TestCase(0.15f, 3)]
        [TestCase(0.2f, 4)]
        [TestCase(0.25f, 5)]
        public void SlowFrame_KeepsGameSpeed(float frameTime, int expectedSteps)
        {
            _updater.Advance(frameTime);

            Assert.AreEqual(frameTime, _updatable.TotalTime, 0.0001f);
            Assert.LessOrEqual(_updatable.LongestStep, 0.0501f);
            Assert.AreEqual(expectedSteps, _updatable.StepCount);
        }

        [Test]
        public void LongPause_IsNotSimulated()
        {
            _updater.Advance(10f);

            Assert.AreEqual(0.25f, _updatable.TotalTime, 0.0001f);
        }

        [Test]
        public void StoppedUpdater_DoesNothing()
        {
            _updater.SetRunning(false);

            _updater.Advance(0.1f);

            Assert.AreEqual(0, _updatable.StepCount);
        }
    }
}
