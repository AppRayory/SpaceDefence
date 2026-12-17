using System;
using UnityEngine;

namespace MoonChain.PlayerInput
{
    public interface ILevelInputService
    {
        event Action HoldStarted;

        bool IsHolding { get; }

        Vector2 ScreenPosition { get; }

        void SetEnabled(bool isEnabled);
    }
}
