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
            hit = default;
            bool hasHit = false;

            for (int index = 0; index < _chain.AliveModules.Count; index++)
            {
                ModuleInstance module = _chain.AliveModules[index];
                if (!SegmentCircle.TryIntersect(from, to, module.Position, module.Setup.HitRadius, out float fraction))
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
