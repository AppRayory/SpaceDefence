using System;
using SpaceDefence.PlayerInput;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class FakeLevelInputService : ILevelInputService
    {
        public event Action HoldStarted;

        public bool IsHolding { get; private set; }
        public Vector2 ScreenPosition { get; set; }

        public void SetEnabled(bool isEnabled)
        {
        }

        public void Hold()
        {
            IsHolding = true;
            HoldStarted?.Invoke();
        }
    }
}
