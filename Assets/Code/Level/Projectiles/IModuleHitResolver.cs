using SpaceDefence.Chain;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public interface IModuleHitResolver
    {
        bool TryFindFirst(Vector3 from, Vector3 to, out ModuleHit hit);

        bool TryFindFirstDuringStep(Vector3 from, Vector3 to, ModuleInstance ignored, out ModuleHit hit);
    }
}
