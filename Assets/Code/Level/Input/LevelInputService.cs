using System;
using SpaceDefence.Events;
using SpaceDefence.Updater;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Zenject;

namespace SpaceDefence.PlayerInput
{
    public sealed class LevelInputService : ILevelInputService, IUpdatable, IInitializable, IDisposable
    {
        private const int NoTouch = -1;

        private readonly IEventsService _events;
        private int _activeTouchId = NoTouch;
        private bool _isMouseHeld;
        private bool _isEnabled;

        public event Action HoldStarted;

        public bool IsHolding => _isEnabled && (_activeTouchId != NoTouch || _isMouseHeld);
        public Vector2 ScreenPosition { get; private set; }

        public LevelInputService(IEventsService events)
        {
            _events = events;
        }

        public void Initialize()
        {
            Application.focusChanged += OnFocusChanged;
        }

        public void Dispose()
        {
            Application.focusChanged -= OnFocusChanged;
        }

        public void SetEnabled(bool isEnabled)
        {
            _isEnabled = isEnabled;
            Release();
        }

        public void OnUpdate(float deltaTime)
        {
            bool wasHolding = IsHolding;
            UpdateTouch();
            if (_activeTouchId == NoTouch)
                UpdateMouse();

            if (!wasHolding && IsHolding)
                HoldStarted?.Invoke();

            _events.SendMessage(new OnAimPointerGameEvent(IsHolding, ScreenPosition));
        }

        private void UpdateTouch()
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null)
            {
                _activeTouchId = NoTouch;
                return;
            }

            if (_activeTouchId != NoTouch)
            {
                if (TryFollowActiveTouch(touchscreen))
                    return;

                _activeTouchId = NoTouch;
            }

            foreach (TouchControl touch in touchscreen.touches)
            {
                if (!touch.press.wasPressedThisFrame || !touch.press.isPressed)
                    continue;

                _isMouseHeld = false;
                _activeTouchId = touch.touchId.ReadValue();
                ScreenPosition = touch.position.ReadValue();
                return;
            }
        }

        private bool TryFollowActiveTouch(Touchscreen touchscreen)
        {
            foreach (TouchControl touch in touchscreen.touches)
            {
                if (touch.touchId.ReadValue() != _activeTouchId || !touch.press.isPressed)
                    continue;

                ScreenPosition = touch.position.ReadValue();
                return true;
            }

            return false;
        }

        private void UpdateMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                _isMouseHeld = false;
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame)
                _isMouseHeld = true;

            if (!mouse.leftButton.isPressed)
                _isMouseHeld = false;

            if (_isMouseHeld)
                ScreenPosition = mouse.position.ReadValue();
        }

        private void OnFocusChanged(bool hasFocus)
        {
            if (!hasFocus)
                Release();
        }

        private void Release()
        {
            _activeTouchId = NoTouch;
            _isMouseHeld = false;
        }
    }
}
