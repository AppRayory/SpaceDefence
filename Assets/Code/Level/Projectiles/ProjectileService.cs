using System.Collections.Generic;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.Updater;
using SpaceDefence.Upgrades;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Projectiles
{
    public sealed class ProjectileService : IProjectileService, IUpdatable
    {
        public const string RootId = "ProjectilesRoot";

        private readonly ProjectilesConfig _projectilesConfig;
        private readonly UpgradesConfig _upgradesConfig;
        private readonly IModuleHitResolver _hitResolver;
        private readonly IObstacleHitResolver _obstacleResolver;
        private readonly IChainSpawnService _chain;
        private readonly IUpgradeService _upgrades;
        private readonly IEventsService _events;
        private readonly ProjectileObjectPool _pool;
        private readonly List<ProjectileInstance> _active = new List<ProjectileInstance>();
        private float _damageCarry;

        public int ActiveCount => _active.Count;

        public ProjectileService(
            ProjectilesConfig projectilesConfig,
            UpgradesConfig upgradesConfig,
            IModuleHitResolver hitResolver,
            IObstacleHitResolver obstacleResolver,
            IChainSpawnService chain,
            IUpgradeService upgrades,
            IEventsService events,
            DiContainer container,
            [Inject(Id = RootId)] Transform root)
        {
            _projectilesConfig = projectilesConfig;
            _upgradesConfig = upgradesConfig;
            _hitResolver = hitResolver;
            _obstacleResolver = obstacleResolver;
            _chain = chain;
            _upgrades = upgrades;
            _events = events;
            _pool = new ProjectileObjectPool(container, root);
        }

        public void Initialize()
        {
            foreach (ProjectileSetup setup in _projectilesConfig.Entries)
                _pool.Prewarm(setup);
        }

        public void Spawn(ProjectileType type, Vector3 muzzlePosition, Vector3 direction, bool isPowerShot)
        {
            ProjectileSetup setup = _projectilesConfig.GetSetup(type);
            ProjectileInstance projectile = _pool.Rent(setup);
            float scale = isPowerShot ? _upgradesConfig.PowerShotScale : 1f;
            int pierces = _upgrades.GetLevel(UpgradeId.PiercingShot);
            int ricochets = _upgrades.GetLevel(UpgradeId.Ricochet);
            projectile.Launch(new ProjectileLaunchData(setup, muzzlePosition, direction, setup.StartHeight, isPowerShot), pierces, ricochets, scale);
            _active.Add(projectile);
        }

        public void DespawnAll()
        {
            foreach (ProjectileInstance projectile in _active)
                _pool.Return(projectile);

            _active.Clear();
            _damageCarry = 0f;
        }

        public void OnUpdate(float deltaTime)
        {
            for (int index = _active.Count - 1; index >= 0; index--)
            {
                ProjectileInstance projectile = _active[index];
                Vector3 from = projectile.GroundPosition;
                projectile.Advance(deltaTime);
                Vector3 to = projectile.GroundPosition;

                bool hasHit = _hitResolver.TryFindFirstDuringStep(from, to, projectile.IgnoredModule, out ModuleHit hit);
                bool hasObstacleHit = _obstacleResolver.TryFindFirst(from, to, out ObstacleHit obstacleHit) && (!hasHit || obstacleHit.Fraction < hit.Fraction);
                bool isStopped = projectile.IsOutOfRange;

                if (hasObstacleHit)
                {
                    Vector3 contact = Vector3.Lerp(from, to, obstacleHit.Fraction);
                    contact.y = projectile.transform.position.y;
                    _events.SendMessage(new OnObstacleHitGameEvent(obstacleHit.Obstacle, contact));
                    isStopped = true;
                }
                else if (hasHit)
                {
                    isStopped = !HitModule(projectile, hit, Vector3.Lerp(from, to, hit.Fraction));
                }

                if (!isStopped)
                    continue;

                _active.RemoveAt(index);
                _pool.Return(projectile);
            }
        }

        private bool HitModule(ProjectileInstance projectile, ModuleHit hit, Vector3 contact)
        {
            ProjectileLaunchData launchData = projectile.LaunchData;
            _chain.ApplyDamage(hit.Module, hit.SpawnVersion, ResolveDamage(launchData, hit.Module), launchData.Direction);

            float slow = _upgrades.GetBonus(UpgradeId.CryoRounds);
            if (slow > 0f)
                _chain.ApplySlow(slow, _upgradesConfig.CryoDuration);

            if (projectile.PiercesLeft > 0)
            {
                projectile.Pierce(hit.Module);
                return true;
            }

            if (projectile.RicochetsLeft > 0 && TryFindRicochetTarget(hit.Module, contact, out ModuleInstance target))
            {
                Vector3 direction = target.Position - contact;
                direction.y = 0f;
                projectile.Ricochet(hit.Module, contact, direction.normalized);
                return true;
            }

            return false;
        }

        private int ResolveDamage(ProjectileLaunchData launchData, ModuleInstance module)
        {
            float damage = launchData.Setup.Damage * (1f + _upgrades.GetBonus(UpgradeId.HeavyPlasma));
            if (module.Setup.Type == ModuleType.Weak)
                damage *= 1f + _upgrades.GetBonus(UpgradeId.WeakSpotScanner);

            if (launchData.IsPowerShot)
                damage *= _upgradesConfig.PowerShotDamage;

            damage += _damageCarry;
            int wholeDamage = Mathf.Max(1, Mathf.FloorToInt(damage));
            _damageCarry = Mathf.Max(0f, damage - wholeDamage);
            return wholeDamage;
        }

        private bool TryFindRicochetTarget(ModuleInstance source, Vector3 contact, out ModuleInstance target)
        {
            float minDistance = _upgradesConfig.RicochetMinDistance;
            target = FindRicochetTarget(source, contact, minDistance * minDistance);
            if (target == null)
                target = FindRicochetTarget(source, contact, 0f);

            return target != null;
        }

        private ModuleInstance FindRicochetTarget(ModuleInstance source, Vector3 contact, float minSqrDistance)
        {
            ModuleInstance target = null;
            float bestSqrDistance = _upgradesConfig.RicochetRange * _upgradesConfig.RicochetRange;

            for (int index = 0; index < _chain.AliveModules.Count; index++)
            {
                ModuleInstance module = _chain.AliveModules[index];
                if (module == source || !module.IsAlive || _chain.IsInTunnel(module))
                    continue;

                Vector3 offset = module.Position - contact;
                offset.y = 0f;
                float sqrDistance = offset.sqrMagnitude;
                if (sqrDistance < minSqrDistance || sqrDistance >= bestSqrDistance || !IsPathClear(source, module, contact))
                    continue;

                bestSqrDistance = sqrDistance;
                target = module;
            }

            return target;
        }

        private bool IsPathClear(ModuleInstance source, ModuleInstance target, Vector3 contact)
        {
            for (int index = 0; index < _chain.AliveModules.Count; index++)
            {
                ModuleInstance module = _chain.AliveModules[index];
                if (module == source || module == target || _chain.IsInTunnel(module))
                    continue;

                if (SegmentCircle.TryIntersect(contact, target.Position, module.Position, module.Setup.HitRadius, out float _))
                    return false;
            }

            return true;
        }
    }
}
