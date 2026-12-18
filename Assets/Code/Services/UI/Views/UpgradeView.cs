using System;
using System.Collections.Generic;
using SpaceDefence.Events;
using SpaceDefence.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace SpaceDefence.UI
{
    public sealed class UpgradeView : UIView, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private const float MaxStep = 1f / 20f;
        private const float FocusKick = 2.2f;
        private const float AlphaSpeed = 3.5f;
        private const float SettleEpsilon = 0.01f;

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private UpgradeCardView[] _cards = Array.Empty<UpgradeCardView>();
        [SerializeField] private RectTransform _rays;
        [SerializeField] private CanvasGroup _raysGroup;

        [Tooltip("Keeps the last explosion in sight before the cards come, seconds.")]
        [SerializeField, Min(0f)] private float _appearDelay = 0.5f;

        [Tooltip("Position of the side cards relative to the focused one.")]
        [SerializeField] private Vector2 _sideOffset = new Vector2(300f, -80f);

        [SerializeField] private float _sideAngle = 7f;
        [SerializeField] private float _focusScale = 1.08f;

        [Tooltip("Brightness of the side cards.")]
        [SerializeField, Range(0f, 1f)] private float _sideDim = 0.82f;

        [Tooltip("The cards fly in from this far below.")]
        [SerializeField] private float _dealDrop = 1400f;

        [SerializeField, Min(0f)] private float _dealStagger = 0.08f;
        [SerializeField, Min(0f)] private float _swipeDistance = 80f;

        [Tooltip("Spring stiffness of the card motion.")]
        [SerializeField, Min(0f)] private float _stiffness = 170f;

        [Tooltip("Spring damping of the card motion.")]
        [SerializeField, Min(0f)] private float _damping = 13f;

        [SerializeField] private float _pickRise = 90f;
        [SerializeField] private float _pickScale = 1.25f;
        [SerializeField] private Vector2 _pickDiscard = new Vector2(520f, -1500f);
        [SerializeField] private float _pickDiscardAngle = 25f;

        [Tooltip("Time from the pick to the next wave, seconds.")]
        [SerializeField, Min(0f)] private float _pickDuration = 1.25f;

        [Tooltip("Rotation speed of the rays behind the picked card, degrees per second.")]
        [SerializeField] private float _raysSpeed = 20f;

        [Tooltip("How far the icon of the focused card bobs, pixels.")]
        [SerializeField] private float _iconBob = 6f;

        private readonly List<UpgradeOffer> _offers = new List<UpgradeOffer>();
        private IEventsService _events;
        private CardMotion[] _motions;
        private Vector2[] _iconBase;
        private Color[][] _tintBase;
        private float[] _tones;
        private int[] _slots;
        private int _visible;
        private float _clock;
        private float _pickTime;
        private bool _isPicking;
        private bool _isChosen;
        private UpgradeCardView _picked;
        private float? _dragStart;

        public override UIViewTypes Type => UIViewTypes.Upgrade;

        [Inject]
        private void Construct(IEventsService events)
        {
            _events = events;
            _events.AddListener<OnUpgradeOffersGameEvent>(OnUpgradeOffers);
            _motions = new CardMotion[_cards.Length];
            _iconBase = new Vector2[_cards.Length];
            _slots = new int[_cards.Length];
            _tintBase = new Color[_cards.Length][];
            _tones = new float[_cards.Length];

            for (int index = 0; index < _cards.Length; index++)
            {
                _motions[index] = new CardMotion(_cards[index].Rect, _cards[index].Group);
                _iconBase[index] = _cards[index].IconRect.anchoredPosition;
                _tintBase[index] = new Color[_cards[index].Tinted.Length];
                for (int graphic = 0; graphic < _tintBase[index].Length; graphic++)
                    _tintBase[index][graphic] = _cards[index].Tinted[graphic].color;
            }
        }

        public override void Show()
        {
            base.Show();
            _group.alpha = 0f;
            _visible = Mathf.Min(_offers.Count, _cards.Length);
            int focus = _visible >= 3 ? 1 : 0;

            for (int index = 0; index < _cards.Length; index++)
            {
                bool isShown = index < _visible;
                _cards[index].gameObject.SetActive(isShown);
                if (!isShown)
                    continue;

                _cards[index].Bind(_offers[index], OnCardClicked);
                _slots[index] = index - focus;
            }

            Deal();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _dragStart = _isPicking ? (float?)null : eventData.position.x;
        }

        public void OnDrag(PointerEventData eventData)
        {
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            float? start = _dragStart;
            _dragStart = null;
            if (_isPicking || !start.HasValue)
                return;

            float delta = eventData.position.x - start.Value;
            if (Mathf.Abs(delta) < _swipeDistance)
                return;

            int index = Array.IndexOf(_slots, delta < 0f ? 1 : -1, 0, _visible);
            if (index >= 0)
                Focus(index);
        }

        private void OnDestroy()
        {
            _events.RemoveListener<OnUpgradeOffersGameEvent>(OnUpgradeOffers);
        }

        private void OnUpgradeOffers(OnUpgradeOffersGameEvent message)
        {
            _offers.Clear();
            _offers.AddRange(message.Offers);
        }

        private void Deal()
        {
            _isPicking = false;
            _isChosen = false;
            _picked = null;
            _clock = 0f;
            int order = 0;

            for (int index = 0; index < _visible; index++)
            {
                CardPose target = GetSlotPose(_slots[index]);
                float delay = _appearDelay + (_slots[index] == 0 ? 0f : _dealStagger * (1 + order++));
                _motions[index].Snap(new CardPose(new Vector2(target.Position.x * 0.3f, -_dealDrop), 0f, 1f, 1f));
                _motions[index].Aim(target, delay);
            }

            _raysGroup.alpha = 0f;
            Order();
            for (int index = 0; index < _visible; index++)
                ApplyTone(index, _slots[index] == 0 ? 1f : _sideDim);

            ApplyFocusVisuals(1f);
        }

        private CardPose GetSlotPose(int slot)
        {
            if (slot == 0)
                return new CardPose(Vector2.zero, 0f, _focusScale, 1f);

            return new CardPose(new Vector2(_sideOffset.x * slot, _sideOffset.y), -_sideAngle * slot, 1f, 1f);
        }

        private void Order()
        {
            for (int index = 0; index < _visible; index++)
            {
                if (_slots[index] != 0)
                    _cards[index].transform.SetAsFirstSibling();
            }

            for (int index = 0; index < _visible; index++)
            {
                if (_slots[index] == 0)
                    _cards[index].transform.SetAsLastSibling();
            }

            _rays.SetAsFirstSibling();
        }

        private void OnCardClicked(UpgradeCardView card)
        {
            int index = Array.IndexOf(_cards, card);
            if (_isPicking || index < 0 || index >= _visible)
                return;

            if (_slots[index] != 0)
            {
                Focus(index);
                return;
            }

            Pick(index);
        }

        private void Focus(int index)
        {
            int center = Array.IndexOf(_slots, 0, 0, _visible);
            if (center < 0 || center == index)
                return;

            _slots[center] = _slots[index];
            _slots[index] = 0;
            _motions[index].Aim(GetSlotPose(0), 0f);
            _motions[index].Kick(FocusKick);
            _motions[center].Aim(GetSlotPose(_slots[center]), 0f);
            Order();
        }

        private void Pick(int index)
        {
            _isPicking = true;
            _pickTime = 0f;
            _picked = _cards[index];

            for (int other = 0; other < _visible; other++)
            {
                if (other == index)
                {
                    _motions[other].Aim(new CardPose(new Vector2(0f, _pickRise), 0f, _pickScale, 1f), 0f);
                    continue;
                }

                float side = _slots[other] < 0 ? -1f : 1f;
                _motions[other].Aim(new CardPose(new Vector2(_pickDiscard.x * side, _pickDiscard.y), -_pickDiscardAngle * side, 1f, 0f), 0f);
            }
        }

        private void Update()
        {
            float deltaTime = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            _clock += deltaTime;
            if (_group.alpha < 1f)
                _group.alpha = Mathf.MoveTowards(_group.alpha, 1f, deltaTime * AlphaSpeed);

            if (_isPicking)
                UpdatePick(deltaTime);
            else
                MoveAlpha(_raysGroup, 0f, deltaTime * 3f);

            if (_raysGroup.alpha > 0f)
                _rays.localEulerAngles = new Vector3(0f, 0f, _rays.localEulerAngles.z - _raysSpeed * deltaTime);

            for (int index = 0; index < _visible; index++)
                _motions[index].Step(deltaTime, _stiffness, _damping);

            ApplyFocusVisuals(deltaTime * 6f);
        }

        private void UpdatePick(float deltaTime)
        {
            _pickTime += deltaTime;
            MoveAlpha(_raysGroup, 1f, deltaTime * 3f);
            if (_isChosen || _pickTime < _pickDuration)
                return;

            _isChosen = true;
            _events.SendMessage(new OnUpgradeChosenGameEvent(_picked.Offer.Setup.Id));
        }

        private void ApplyFocusVisuals(float blend)
        {
            for (int index = 0; index < _visible; index++)
            {
                UpgradeCardView card = _cards[index];
                bool isFocused = _slots[index] == 0;
                Color glow = card.FocusGlow.color;
                float glowAlpha = Mathf.MoveTowards(glow.a, isFocused ? 1f : 0f, blend);
                if (!Mathf.Approximately(glowAlpha, glow.a))
                {
                    glow.a = glowAlpha;
                    card.FocusGlow.color = glow;
                }

                ApplyTone(index, Mathf.MoveTowards(_tones[index], isFocused ? 1f : _sideDim, blend));

                Vector2 iconPosition = _iconBase[index];
                if (isFocused && !_isPicking)
                    iconPosition.y += Mathf.Sin(_clock * 4f) * _iconBob;

                if (card.IconRect.anchoredPosition != iconPosition)
                    card.IconRect.anchoredPosition = iconPosition;
            }
        }

        private void ApplyTone(int index, float tone)
        {
            if (Mathf.Approximately(_tones[index], tone))
                return;

            _tones[index] = tone;
            Graphic[] tinted = _cards[index].Tinted;
            for (int graphic = 0; graphic < tinted.Length; graphic++)
            {
                Color baseColor = _tintBase[index][graphic];
                tinted[graphic].color = new Color(baseColor.r * tone, baseColor.g * tone, baseColor.b * tone, baseColor.a);
            }
        }

        private static void MoveAlpha(CanvasGroup group, float target, float step)
        {
            if (!Mathf.Approximately(group.alpha, target))
                group.alpha = Mathf.MoveTowards(group.alpha, target, step);
        }

        private readonly struct CardPose
        {
            public readonly Vector2 Position;
            public readonly float Angle;
            public readonly float Scale;
            public readonly float Alpha;

            public CardPose(Vector2 position, float angle, float scale, float alpha)
            {
                Position = position;
                Angle = angle;
                Scale = scale;
                Alpha = alpha;
            }
        }

        private sealed class CardMotion
        {
            private readonly RectTransform _rect;
            private readonly CanvasGroup _group;
            private readonly Vector2 _base;
            private Vector2 _position;
            private Vector2 _velocity;
            private Vector2 _targetPosition;
            private float _angle;
            private float _angleVelocity;
            private float _targetAngle;
            private float _scale = 1f;
            private float _scaleVelocity;
            private float _targetScale = 1f;
            private float _alpha = 1f;
            private float _targetAlpha = 1f;
            private float _delay;
            private bool _isSettled;

            public CardMotion(RectTransform rect, CanvasGroup group)
            {
                _rect = rect;
                _group = group;
                _base = rect.anchoredPosition;
            }

            public void Snap(CardPose pose)
            {
                _position = pose.Position;
                _targetPosition = pose.Position;
                _angle = pose.Angle;
                _targetAngle = pose.Angle;
                _scale = pose.Scale;
                _targetScale = pose.Scale;
                _alpha = pose.Alpha;
                _targetAlpha = pose.Alpha;
                _velocity = Vector2.zero;
                _angleVelocity = 0f;
                _scaleVelocity = 0f;
                _delay = 0f;
                _isSettled = true;
                Apply();
            }

            public void Aim(CardPose pose, float delay)
            {
                _targetPosition = pose.Position;
                _targetAngle = pose.Angle;
                _targetScale = pose.Scale;
                _targetAlpha = pose.Alpha;
                _delay = delay;
                _isSettled = false;
            }

            public void Kick(float scaleVelocity)
            {
                _scaleVelocity += scaleVelocity;
                _isSettled = false;
            }

            public void Step(float deltaTime, float stiffness, float damping)
            {
                if (_isSettled)
                    return;

                if (_delay > 0f)
                {
                    _delay -= deltaTime;
                    return;
                }

                _velocity += (stiffness * (_targetPosition - _position) - damping * _velocity) * deltaTime;
                _position += _velocity * deltaTime;
                _angleVelocity += (stiffness * (_targetAngle - _angle) - damping * _angleVelocity) * deltaTime;
                _angle += _angleVelocity * deltaTime;
                _scaleVelocity += (stiffness * (_targetScale - _scale) - damping * _scaleVelocity) * deltaTime;
                _scale += _scaleVelocity * deltaTime;
                _alpha = Mathf.MoveTowards(_alpha, _targetAlpha, deltaTime * AlphaSpeed);
                _isSettled = IsAtRest();
                if (_isSettled)
                    Snap(new CardPose(_targetPosition, _targetAngle, _targetScale, _targetAlpha));
                else
                    Apply();
            }

            private bool IsAtRest()
            {
                return (_targetPosition - _position).sqrMagnitude < SettleEpsilon
                    && _velocity.sqrMagnitude < SettleEpsilon
                    && Mathf.Abs(_targetAngle - _angle) < SettleEpsilon
                    && Mathf.Abs(_angleVelocity) < SettleEpsilon
                    && Mathf.Abs(_targetScale - _scale) < SettleEpsilon * 0.1f
                    && Mathf.Abs(_scaleVelocity) < SettleEpsilon
                    && Mathf.Approximately(_alpha, _targetAlpha);
            }

            private void Apply()
            {
                _rect.anchoredPosition = _base + _position;
                _rect.localEulerAngles = new Vector3(0f, 0f, _angle);
                _rect.localScale = Vector3.one * _scale;
                _group.alpha = _alpha;
            }
        }
    }
}
