using System;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SpaceDefence.UI
{
    public sealed class HudView : UIView
    {
        private const float DangerColorThreshold = 0.1f;

        [Tooltip("Module marks from the first module to the last one.")]
        [SerializeField] private Image[] _marks = Array.Empty<Image>();
        [SerializeField] private Sprite _regularSprite;
        [SerializeField] private Sprite _weakSprite;
        [SerializeField] private Image _progressFill;
        [SerializeField] private RectTransform _pointer;
        [SerializeField] private Color _inkColor = Color.black;
        [SerializeField] private Color _dangerColor = Color.red;
        [SerializeField, Range(0f, 1f)] private float _destroyedAlpha = 0.17f;

        private IEventsService _events;
        private Canvas _canvas;

        public override UIViewTypes Type => UIViewTypes.Hud;

        [Inject]
        private void Construct(IEventsService events)
        {
            _events = events;
            _canvas = GetComponentInParent<Canvas>(true).rootCanvas;
            _events.AddListener<OnLevelStartedGameEvent>(OnLevelStarted);
            _events.AddListener<OnModuleDestroyedGameEvent>(OnModuleDestroyed);
            _events.AddListener<OnLevelProgressGameEvent>(OnProgress);
            _events.AddListener<OnAimPointerGameEvent>(OnAimPointer);
            _events.AddListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        private void OnDestroy()
        {
            if (_events == null)
                return;

            _events.RemoveListener<OnLevelStartedGameEvent>(OnLevelStarted);
            _events.RemoveListener<OnModuleDestroyedGameEvent>(OnModuleDestroyed);
            _events.RemoveListener<OnLevelProgressGameEvent>(OnProgress);
            _events.RemoveListener<OnAimPointerGameEvent>(OnAimPointer);
            _events.RemoveListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        private void OnLevelStarted(OnLevelStartedGameEvent message)
        {
            for (int index = 0; index < _marks.Length; index++)
            {
                bool isUsed = index < message.Chain.Count;
                _marks[index].gameObject.SetActive(isUsed);
                if (!isUsed)
                    continue;

                bool isWeak = message.Chain[index] == ModuleType.Weak;
                _marks[index].sprite = isWeak ? _weakSprite : _regularSprite;
                _marks[index].color = isWeak ? _dangerColor : _inkColor;
            }
        }

        private void OnModuleDestroyed(OnModuleDestroyedGameEvent message)
        {
            Color color = _inkColor;
            color.a = _destroyedAlpha;
            _marks[message.Index].color = color;
        }

        private void OnProgress(OnLevelProgressGameEvent message)
        {
            _progressFill.fillAmount = message.Progress;
            _progressFill.color = message.Danger > DangerColorThreshold ? _dangerColor : _inkColor;
        }

        private void OnAimPointer(OnAimPointerGameEvent message)
        {
            if (_pointer.gameObject.activeSelf != message.IsHolding)
                _pointer.gameObject.SetActive(message.IsHolding);

            if (message.IsHolding)
                _pointer.position = message.ScreenPosition;
        }

        private void OnLevelFinished(OnLevelFinishedGameEvent message)
        {
            _pointer.gameObject.SetActive(false);
        }
    }
}
