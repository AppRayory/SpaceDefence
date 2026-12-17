using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Updater
{
    public sealed class UpdaterService : MonoBehaviour, IUpdaterService
    {
        private const float MaxDeltaTime = 0.05f;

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
            float deltaTime = Mathf.Min(Time.deltaTime, MaxDeltaTime);
            for (int index = 0; index < _updatables.Count && _isRunning; index++)
                _updatables[index].OnUpdate(deltaTime);
        }
    }
}
