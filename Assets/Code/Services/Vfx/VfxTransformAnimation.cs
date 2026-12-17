using TMPro;
using UnityEngine;

namespace SpaceDefence.Vfx
{
    public sealed class VfxTransformAnimation : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Transform _target;
        [SerializeField] private Renderer _renderer;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private AnimationCurve _scale = AnimationCurve.Constant(0f, 1f, 1f);
        [SerializeField] private AnimationCurve _alpha = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        [SerializeField] private AnimationCurve _height = AnimationCurve.Constant(0f, 1f, 0f);

        private MaterialPropertyBlock _properties;

        public void Evaluate(float progress)
        {
            _target.localScale = Vector3.one * _scale.Evaluate(progress);
            _target.localPosition = Vector3.up * _height.Evaluate(progress);
            float alpha = _alpha.Evaluate(progress);

            if (_label != null)
                _label.alpha = alpha;

            if (_renderer == null)
                return;

            _properties ??= new MaterialPropertyBlock();
            _properties.SetColor(BaseColorId, new Color(_color.r, _color.g, _color.b, _color.a * alpha));
            _renderer.SetPropertyBlock(_properties);
        }
    }
}
