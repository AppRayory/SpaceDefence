using DG.Tweening;
using SpaceDefence.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SpaceDefence.UI
{
    public sealed class ResultView : UIView
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _card;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Image _restartBackground;
        [SerializeField] private string _victoryTitle;
        [SerializeField] private string _defeatTitle;
        [SerializeField] private Color _victoryColor = Color.blue;
        [SerializeField] private Color _defeatColor = Color.red;
        [SerializeField, Min(0f)] private float _appearDuration = 0.25f;
        [SerializeField, Min(0f)] private float _buttonDelay = 0.35f;

        [Tooltip("Keeps the explosion at the reactor in sight before the defeat card appears, seconds.")]
        [SerializeField, Min(0f)] private float _defeatDelay = 0.6f;

        [SerializeField] private float _appearOffset = -90f;

        private IEventsService _events;
        private Sequence _sequence;
        private float _appearDelay;

        public override UIViewTypes Type => UIViewTypes.Result;

        [Inject]
        private void Construct(IEventsService events)
        {
            _events = events;
            _events.AddListener<OnLevelFinishedGameEvent>(OnLevelFinished);
            _restartButton.onClick.AddListener(OnRestartClicked);
        }

        public override void Show()
        {
            base.Show();
            _restartButton.interactable = false;
            _group.alpha = 0f;
            _card.anchoredPosition = new Vector2(0f, _appearOffset);

            _sequence?.Kill();
            _sequence = DOTween.Sequence()
                .Join(DOTween.To(() => _group.alpha, value => _group.alpha = value, 1f, _appearDuration))
                .Join(DOTween.To(() => _card.anchoredPosition, value => _card.anchoredPosition = value, Vector2.zero, _appearDuration).SetEase(Ease.OutCubic))
                .InsertCallback(_buttonDelay, () => _restartButton.interactable = true)
                .PrependInterval(_appearDelay)
                .SetUpdate(true);
        }

        public override void Hide()
        {
            _sequence?.Kill();
            _sequence = null;
            base.Hide();
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
            _events.RemoveListener<OnLevelFinishedGameEvent>(OnLevelFinished);
        }

        private void OnLevelFinished(OnLevelFinishedGameEvent message)
        {
            _appearDelay = message.IsVictory ? 0f : _defeatDelay;
            _title.text = message.IsVictory ? _victoryTitle : _defeatTitle;
            _restartBackground.color = message.IsVictory ? _victoryColor : _defeatColor;
        }

        private void OnRestartClicked()
        {
            _events.SendMessage(new OnRestartRequestedGameEvent());
        }
    }
}
