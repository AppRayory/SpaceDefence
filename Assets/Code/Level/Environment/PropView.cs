using UnityEngine;

namespace SpaceDefence.Environment
{
    public sealed class PropView : ObstacleView
    {
        private const float HitWobbleDuration = 0.45f;
        private const float HitWobbleFrequency = 38f;

        [SerializeField] private Transform _head;

        [Tooltip("How far the head turns to each side, degrees.")]
        [SerializeField, Range(0f, 90f)] private float _swayAngle = 35f;

        [Tooltip("Speed of the side to side turn, radians per second.")]
        [SerializeField, Min(0f)] private float _swaySpeed = 0.7f;

        [Tooltip("Shift of the turn so that props do not move in sync, radians.")]
        [SerializeField] private float _swayPhase;

        [Tooltip("How strongly the head shakes after a hit, degrees.")]
        [SerializeField, Min(0f)] private float _hitWobbleAngle = 14f;

        private float _hitTime;

        public override void PlayHit()
        {
            _hitTime = HitWobbleDuration;
        }

        private void Update()
        {
            _hitTime = Mathf.Max(0f, _hitTime - Time.deltaTime);
            float wobble = Mathf.Sin(_hitTime * HitWobbleFrequency) * _hitWobbleAngle * (_hitTime / HitWobbleDuration);
            float sway = Mathf.Sin(Time.time * _swaySpeed + _swayPhase) * _swayAngle;
            _head.localRotation = Quaternion.Euler(0f, sway + wobble, 0f);
        }
    }
}
