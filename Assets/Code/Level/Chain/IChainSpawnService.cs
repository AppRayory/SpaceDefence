using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Chain
{
    public interface IChainSpawnService
    {
        IReadOnlyList<ModuleInstance> Modules { get; }
        IReadOnlyList<ModuleInstance> AliveModules { get; }
        float LeadDistance { get; }

        void SpawnChain();

        void DespawnAll();

        void SetMoving(bool isMoving);

        void ExplodeLead();

        void PlayArrivalHop();

        void ApplyDamage(ModuleInstance module, int spawnVersion, int damage, Vector3 direction);
    }
}
