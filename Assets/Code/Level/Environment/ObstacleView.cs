using UnityEngine;

namespace SpaceDefence.Environment
{
    public class ObstacleView : MonoBehaviour
    {
        [Tooltip("Radius on the ground that stops projectiles, meters.")]
        [SerializeField, Min(0.1f)] private float _hitRadius = 0.55f;

        public Vector3 Position => transform.position;
        public float HitRadius => _hitRadius * transform.lossyScale.x;

        public virtual void PlayHit()
        {
        }
    }
}
