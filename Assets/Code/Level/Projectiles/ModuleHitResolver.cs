using SpaceDefence.Chain;
using UnityEngine;

namespace SpaceDefence.Projectiles
{
    public sealed class ModuleHitResolver : IModuleHitResolver
    {
        private readonly IChainSpawnService _chain;

        public ModuleHitResolver(IChainSpawnService chain)
        {
            _chain = chain;
        }

        public bool TryFindFirst(Vector3 from, Vector3 to, out ModuleHit hit)
        {
            return TryFind(from, to, false, out hit);
        }

        public bool TryFindFirstDuringStep(Vector3 from, Vector3 to, out ModuleHit hit)
        {
            return TryFind(from, to, true, out hit);
        }

        private bool TryFind(Vector3 from, Vector3 to, bool includeModuleMotion, out ModuleHit hit)
        {
            hit = default;
            bool hasHit = false;

            for (int index = 0; index < _chain.AliveModules.Count; index++)
            {
                ModuleInstance module = _chain.AliveModules[index];
                Vector3 center = includeModuleMotion ? module.PreviousPosition : module.Position;
                Vector3 relativeTo = to - (module.Position - center);
                if (!SegmentCircle.TryIntersect(from, relativeTo, center, module.Setup.HitRadius, out float fraction))
                    continue;

                if (hasHit && fraction >= hit.Fraction)
                    continue;

                hasHit = true;
                hit = new ModuleHit(module, module.SpawnVersion, fraction);
            }

            return hasHit;
        }
    }
}
