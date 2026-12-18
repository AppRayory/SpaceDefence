using System;
using SpaceDefence.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SpaceDefence.UI
{
    public sealed class UpgradeCardView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Graphic _focusGlow;
        [SerializeField] private Image _iconBackground;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private Image[] _pips = Array.Empty<Image>();
        [SerializeField] private Graphic[] _tinted = Array.Empty<Graphic>();
        [SerializeField] private Color _pipEmptyColor = Color.gray;
        [SerializeField] private Color _nextLevelColor = Color.green;

        private Action<UpgradeCardView> _onClick;

        public RectTransform Rect => (RectTransform)transform;
        public CanvasGroup Group => _group;
        public Graphic FocusGlow => _focusGlow;
        public RectTransform IconRect => _iconBackground.rectTransform;
        public Graphic[] Tinted => _tinted;
        public UpgradeOffer Offer { get; private set; }

        public void Bind(UpgradeOffer offer, Action<UpgradeCardView> onClick)
        {
            Offer = offer;
            _onClick = onClick;
            _iconBackground.color = offer.Setup.Tint;
            _icon.sprite = offer.Setup.Icon;
            _title.text = offer.Setup.Title;
            _description.text = offer.Description;

            for (int index = 0; index < _pips.Length; index++)
            {
                bool isUsed = index < offer.Setup.MaxLevel;
                _pips[index].gameObject.SetActive(isUsed);
                if (!isUsed)
                    continue;

                if (index < offer.Level)
                    _pips[index].color = offer.Setup.Tint;
                else if (index == offer.Level)
                    _pips[index].color = _nextLevelColor;
                else
                    _pips[index].color = _pipEmptyColor;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.dragging)
                return;

            _onClick.Invoke(this);
        }
    }
}
