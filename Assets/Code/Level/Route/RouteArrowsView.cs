using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace SpaceDefence.Route
{
    public sealed class RouteArrowsView : MonoBehaviour
    {
        private const float ArrowHeight = 0.1f;
        private const float EndFadeDistance = 1f;

        [SerializeField] private Mesh _arrowMesh;
        [SerializeField] private Material _arrowMaterial;

        [Tooltip("Distance between neighbouring arrows, meters.")]
        [SerializeField, Min(0.5f)] private float _spacing = 1.5f;

        [Tooltip("How fast the arrows flow towards the reactor, meters per second.")]
        [SerializeField, Min(0f)] private float _speed = 0.3f;

        private IRouteService _route;
        private Matrix4x4[] _matrices;

        [Inject]
        private void Construct(IRouteService route)
        {
            _route = route;
            _matrices = new Matrix4x4[Mathf.CeilToInt(_route.Length / _spacing)];
        }

        private void LateUpdate()
        {
            float offset = Mathf.Repeat(Time.time * _speed, _spacing);

            for (int index = 0; index < _matrices.Length; index++)
            {
                float distance = index * _spacing + offset;
                float edgeDistance = Mathf.Min(distance, _route.Length - distance);
                float scale = Mathf.Clamp01(edgeDistance / EndFadeDistance);
                RoutePose pose = _route.Evaluate(distance);
                Quaternion rotation = Quaternion.LookRotation(pose.Forward, Vector3.up);
                _matrices[index] = Matrix4x4.TRS(pose.Position + Vector3.up * ArrowHeight, rotation, Vector3.one * scale);
            }

            Graphics.DrawMeshInstanced(_arrowMesh, 0, _arrowMaterial, _matrices, _matrices.Length, null, ShadowCastingMode.Off, false);
        }
    }
}
