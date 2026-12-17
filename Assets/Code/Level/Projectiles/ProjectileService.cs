using System.Collections.Generic;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Updater;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Projectiles
{
    public sealed class ProjectileService : IProjectileService, IUpdatable
    {
        public const string RootId = "ProjectilesRoot";

        private readonly ProjectilesConfig _projectilesConfig;
        private readonly IModuleHitResolver _hitResolver;
        private readonly IChainSpawnService _chain;
        private readonly ProjectileObjectPool _pool;
        private readonly List<ProjectileInstance> _active = new List<ProjectileInstance>();

        public int ActiveCount => _active.Count;

        public ProjectileService(
            ProjectilesConfig projectilesConfig,
            IModuleHitResolver hitResolver,
            IChainSpawnService chain,
            DiContainer container,
            [Inject(Id = RootId)] Transform root)
        {
            _projectilesConfig = projectilesConfig;
            _hitResolver = hitResolver;
            _chain = chain;
            _pool = new ProjectileObjectPool(container, root);
        }

        public void Initialize()
        {
            foreach (ProjectileSetup setup in _projectilesConfig.Entries)
                _pool.Prewarm(setup);
        }

        public void Spawn(ProjectileType type, Vector3 muzzlePosition, Vector3 direction)
        {
            ProjectileSetup setup = _projectilesConfig.GetSetup(type);
            ProjectileInstance projectile = _pool.Rent(setup);
            projectile.Launch(new ProjectileLaunchData(setup, muzzlePosition, direction));
            _active.Add(projectile);
        }

        public void DespawnAll()
        {
            foreach (ProjectileInstance projectile in _active)
                _pool.Return(projectile);

            _active.Clear();
        }

        public void OnUpdate(float deltaTime)
        {
            for (int index = _active.Count - 1; index >= 0; index--)
            {
                ProjectileInstance projectile = _active[index];
                Vector3 from = projectile.GroundPosition;
                projectile.Advance(deltaTime);

                bool hasHit = _hitResolver.TryFindFirstDuringStep(from, projectile.GroundPosition, out ModuleHit hit);
                if (hasHit)
                {
                    ProjectileLaunchData launchData = projectile.LaunchData;
                    _chain.ApplyDamage(hit.Module, hit.SpawnVersion, launchData.Setup.Damage, launchData.Direction);
                }

                if (!hasHit && !projectile.IsOutOfRange)
                    continue;

                _active.RemoveAt(index);
                _pool.Return(projectile);
            }
        }
    }
}
