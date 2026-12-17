using System;
using TMPro;
using UnityEngine;

namespace SpaceDefence.Vfx
{
    public sealed class VfxInstance : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _duration = 1f;
        [SerializeField] private ParticleSystem[] _particles = Array.Empty<ParticleSystem>();
        [SerializeField] private VfxTransformAnimation _animation;
        [SerializeField] private TMP_Text _label;

        private Action<VfxInstance> _onFinished;
        private float _elapsed;

        public VfxId Id { get; private set; }

        public void Play(VfxId id, Vector3 position, string text, Action<VfxInstance> onFinished)
        {
            Id = id;
            _onFinished = onFinished;
            _elapsed = 0f;
            transform.position = position;
            gameObject.SetActive(true);

            if (_label != null)
                _label.text = text;

            if (_animation != null)
                _animation.Evaluate(0f);

            foreach (ParticleSystem particles in _particles)
                particles.Play(true);
        }

        public void Stop()
        {
            foreach (ParticleSystem particles in _particles)
                particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            gameObject.SetActive(false);
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            if (_animation != null)
                _animation.Evaluate(Mathf.Clamp01(_elapsed / _duration));

            if (_elapsed >= _duration)
                _onFinished.Invoke(this);
        }
    }
}
