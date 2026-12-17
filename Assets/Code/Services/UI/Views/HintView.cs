using UnityEngine;

namespace SpaceDefence.UI
{
    public sealed class HintView : UIView
    {
        [SerializeField] private RectTransform _finger;
        [SerializeField, Min(0f)] private float _amplitude = 130f;
        [SerializeField, Min(0.1f)] private float _speed = 2.2f;

        private Vector2 _origin;

        public override UIViewTypes Type => UIViewTypes.Hint;

        private void Awake()
        {
            _origin = _finger.anchoredPosition;
        }

        private void Update()
        {
            _finger.anchoredPosition = _origin + Vector2.right * (Mathf.Sin(Time.time * _speed) * _amplitude);
        }
    }
}
