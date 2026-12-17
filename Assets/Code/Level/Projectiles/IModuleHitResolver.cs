using UnityEngine;

namespace MoonChain.Projectiles
{
    public interface IModuleHitResolver
    {
        bool TryFindFirst(Vector3 from, Vector3 to, out ModuleHit hit);
    }
}
