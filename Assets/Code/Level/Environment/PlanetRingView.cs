using UnityEngine;

namespace SpaceDefence.Environment
{
    public sealed class PlanetRingView : MonoBehaviour
    {
        [Tooltip("How fast the ring turns around the planet, degrees per second.")]
        [SerializeField] private float _speed = 8f;

        private void Update()
        {
            transform.Rotate(0f, _speed * Time.deltaTime, 0f, Space.Self);
        }
    }
}
