using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Updater
{
    public sealed class UpdaterService : MonoBehaviour, IUpdaterService
    {
        private const float MaxStepTime = 0.05f;
        private const float MaxFrameTime = 0.25f;
        private const float StepTolerance = 0.001f;

        private readonly List<IUpdatable> _updatables = new List<IUpdatable>();
        private bool _isRunning;

        public void Register(IUpdatable updatable)
        {
            _updatables.Add(updatable);
        }

        public void SetRunning(bool isRunning)
        {
            _isRunning = isRunning;
        }

        private void Update()
        {
            Advance(Time.deltaTime);
        }

        public void Advance(float frameTime)
        {
            float simulatedTime = Mathf.Min(frameTime, MaxFrameTime);
            int stepCount = Mathf.CeilToInt(simulatedTime / MaxStepTime - StepTolerance);
            for (int step = 0; step < stepCount && _isRunning; step++)
                Step(simulatedTime / stepCount);
        }

        private void Step(float deltaTime)
        {
            for (int index = 0; index < _updatables.Count && _isRunning; index++)
                _updatables[index].OnUpdate(deltaTime);
        }
    }
}
