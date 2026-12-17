using SpaceDefence.Events;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Outcome
{
    public sealed class ReactorView : MonoBehaviour
    {
        private const float BreathSpeed = 3f;
        private const float BreathAmplitude = 0.04f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Transform _core;
        [SerializeField] private Renderer _coreRenderer;
        [SerializeField] private Renderer _glowRenderer;
        [SerializeField] private Renderer _alarmRing;
        [SerializeField] private Color _calmColor = Color.cyan;
        [SerializeField] private Color _alarmColor = Color.red;

        private IEventsService _events;
        private MaterialPropertyBlock _properties;
        private Vector3 _coreScale;
        private float _danger;
        private float _pulsePhase;
        private bool _isLost;

        [Inject]
        private void Construct(IEventsService events)
        {
            _events = events;
            _properties = new MaterialPropertyBlock();
            _coreScale = _core.localScale;
            _events.AddListener<OnLevelStartedGameEvent>(OnLevelStarted);
            _events.AddListener<OnLevelProgressGameEvent>(OnProgress);
            _events.AddListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        private void OnDestroy()
        {
            if (_events == null)
                return;

            _events.RemoveListener<OnLevelStartedGameEvent>(OnLevelStarted);
            _events.RemoveListener<OnLevelProgressGameEvent>(OnProgress);
            _events.RemoveListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        private void LateUpdate()
        {
            _pulsePhase += (6f + _danger * 5f) * Time.deltaTime;
            float alarm = _isLost ? 1f : _danger * (0.5f + 0.5f * Mathf.Sin(_pulsePhase));

            _core.localScale = _coreScale * (1f + BreathAmplitude * Mathf.Sin(Time.time * BreathSpeed) + alarm * 0.1f);
            Color color = Color.Lerp(_calmColor, _alarmColor, alarm);
            ApplyColor(_coreRenderer, color);
            ApplyColor(_glowRenderer, new Color(color.r, color.g, color.b, 0.55f));

            bool isRingVisible = alarm > 0.02f;
            if (_alarmRing.gameObject.activeSelf != isRingVisible)
                _alarmRing.gameObject.SetActive(isRingVisible);

            if (!isRingVisible)
                return;

            _alarmRing.transform.localScale = Vector3.one * (1f + alarm * 0.18f);
            ApplyColor(_alarmRing, new Color(_alarmColor.r, _alarmColor.g, _alarmColor.b, alarm * 0.8f));
        }

        private void ApplyColor(Renderer target, Color color)
        {
            _properties.SetColor(BaseColorId, color);
            target.SetPropertyBlock(_properties);
        }

        private void OnLevelStarted(OnLevelStartedGameEvent message)
        {
            _danger = 0f;
            _isLost = false;
        }

        private void OnProgress(OnLevelProgressGameEvent message)
        {
            _danger = message.Danger;
        }

        private void OnLevelFinished(OnLevelFinishedGameEvent message)
        {
            _isLost = !message.IsVictory;
        }
    }
}
