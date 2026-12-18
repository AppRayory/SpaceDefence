using System.Collections.Generic;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.Route;
using SpaceDefence.Updater;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Chain
{
    public sealed class ChainSpawnService : IChainSpawnService, IUpdatable
    {
        public const string RootId = "ModulesRoot";

        private const float TurnLookAhead = 1.2f;
        private const float EntrySlowdownDistance = 3f;

        private readonly LevelConfig _levelConfig;
        private readonly ModulesConfig _modulesConfig;
        private readonly IRouteService _route;
        private readonly IWaveService _waves;
        private readonly IUpgradeService _upgrades;
        private readonly IEventsService _events;
        private readonly ModuleObjectPool _pool;
        private readonly List<ModuleInstance> _modules = new List<ModuleInstance>();
        private readonly List<ModuleInstance> _aliveModules = new List<ModuleInstance>();
        private readonly Queue<ModuleDamage> _pendingDamage = new Queue<ModuleDamage>();
        private float _headDistance;
        private float _slow;
        private float _slowTime;
        private bool _isMoving;

        public IReadOnlyList<ModuleInstance> Modules => _modules;
        public IReadOnlyList<ModuleInstance> AliveModules => _aliveModules;
        public float LeadDistance => _aliveModules.Count > 0 ? GetModuleDistance(_aliveModules[0].Index) : 0f;

        public ChainSpawnService(
            LevelConfig levelConfig,
            ModulesConfig modulesConfig,
            IRouteService route,
            IWaveService waves,
            IUpgradeService upgrades,
            IEventsService events,
            DiContainer container,
            [Inject(Id = RootId)] Transform root)
        {
            _levelConfig = levelConfig;
            _modulesConfig = modulesConfig;
            _route = route;
            _waves = waves;
            _upgrades = upgrades;
            _events = events;
            _pool = new ModuleObjectPool(container, modulesConfig, root);
        }

        public void Initialize()
        {
            _pool.Prewarm();
        }

        public bool IsInTunnel(ModuleInstance module)
        {
            return GetModuleDistance(module.Index) < _levelConfig.TunnelExitDistance - module.Setup.HitRadius * 0.5f;
        }

        public void SpawnChain()
        {
            _headDistance = _levelConfig.SpawnHeadDistance;
            ModuleType[] chain = _waves.CurrentWave.Chain;

            for (int index = 0; index < chain.Length; index++)
            {
                ModuleType type = chain[index];
                ModuleInstance module = _pool.Rent(type);
                RoutePose pose = _route.Evaluate(GetModuleDistance(index));
                ModuleSetup setup = _modulesConfig.GetSetup(type);
                int maxHitPoints = Mathf.Max(1, Mathf.RoundToInt(setup.MaxHitPoints * _waves.CurrentWave.HitPointsMultiplier));
                module.Activate(index, setup, maxHitPoints, pose, GetTurn(index, pose), _pool.Return);
                module.View.SetInTunnel(IsInTunnel(module));
                _modules.Add(module);
                _aliveModules.Add(module);
            }
        }

        public void DespawnAll()
        {
            foreach (ModuleInstance module in _modules)
                module.Despawn();

            _modules.Clear();
            _aliveModules.Clear();
            _pendingDamage.Clear();
            _isMoving = false;
            _slow = 0f;
            _slowTime = 0f;
        }

        public void SetMoving(bool isMoving)
        {
            _isMoving = isMoving;
        }

        public void ExplodeLead()
        {
            ModuleInstance lead = _aliveModules[0];
            lead.DestroyModule();
            RemoveDestroyed(lead);
            _events.SendMessage(new OnModuleExplodedGameEvent(lead.Position));
        }

        public void PlayArrivalHop()
        {
            foreach (ModuleInstance module in _aliveModules)
                module.View.PlayHop();
        }

        public void OnUpdate(float deltaTime)
        {
            float remainingEntry = _levelConfig.StartHeadDistance - _headDistance;

            if (remainingEntry > 0f)
                _headDistance += Mathf.Min(remainingEntry, GetEntrySpeed(remainingEntry) * deltaTime);
            else if (_isMoving)
                _headDistance += GetWaveSpeed() * (1f - GetSlow(deltaTime)) * deltaTime;
            else
                return;

            foreach (ModuleInstance module in _aliveModules)
            {
                RoutePose pose = _route.Evaluate(GetModuleDistance(module.Index));
                module.SetPose(pose, GetTurn(module.Index, pose));
                module.View.SetInTunnel(IsInTunnel(module));
            }
        }

        public void ApplyDamage(ModuleInstance module, int spawnVersion, int damage, Vector3 direction)
        {
            if (!module.IsAlive || module.SpawnVersion != spawnVersion)
                return;

            _pendingDamage.Enqueue(new ModuleDamage(module.Index, damage, direction, false));

            while (_pendingDamage.Count > 0)
                ResolveDamage(_pendingDamage.Dequeue());
        }

        public void ApplySlow(float amount, float duration)
        {
            _slow = Mathf.Clamp01(amount);
            _slowTime = duration;
        }

        private float GetSlow(float deltaTime)
        {
            _slowTime = Mathf.Max(0f, _slowTime - deltaTime);
            return _slowTime > 0f ? _slow : 0f;
        }

        private void ResolveDamage(ModuleDamage damage)
        {
            ModuleInstance module = _modules[damage.ModuleIndex];
            if (!module.IsAlive)
                return;

            int previousSegments = module.View.VisibleSegmentCount;
            bool isDestroyed = module.TakeDamage(damage.Amount, damage.Direction);
            _events.SendMessage(new OnModuleDamagedGameEvent(
                module.Index,
                module.Setup.Type,
                damage.Amount,
                module.HitPoints,
                module.Position,
                damage.Direction,
                damage.IsBlast,
                module.View.VisibleSegmentCount < previousSegments));

            if (!isDestroyed)
                return;

            RemoveDestroyed(module);

            if (module.Setup.NeighbourBlastDamage <= 0)
                return;

            _events.SendMessage(new OnModuleExplodedGameEvent(module.Position));
            EnqueueBlast(module.Index - 1, module);
            EnqueueBlast(module.Index + 1, module);
        }

        private void RemoveDestroyed(ModuleInstance module)
        {
            _aliveModules.Remove(module);
            _events.SendMessage(new OnModuleDestroyedGameEvent(module.Index, module.Setup.Type, module.Position));
        }

        private void EnqueueBlast(int neighbourIndex, ModuleInstance source)
        {
            if (neighbourIndex < 0 || neighbourIndex >= _modules.Count)
                return;

            Vector3 direction = (_modules[neighbourIndex].Position - source.Position).normalized;
            float blastScale = _waves.CurrentWave.HitPointsMultiplier * (1f + _upgrades.GetBonus(UpgradeId.ChainReaction));
            int blastDamage = Mathf.RoundToInt(source.Setup.NeighbourBlastDamage * blastScale);
            _pendingDamage.Enqueue(new ModuleDamage(neighbourIndex, blastDamage, direction, true));
        }

        private float GetEntrySpeed(float remainingEntry)
        {
            return Mathf.Lerp(GetWaveSpeed(), _levelConfig.EntrySpeed, remainingEntry / EntrySlowdownDistance);
        }

        private float GetWaveSpeed()
        {
            return _levelConfig.ChainSpeed * _waves.CurrentWave.SpeedMultiplier;
        }

        private float GetModuleDistance(int index)
        {
            return _headDistance - index * _levelConfig.ModuleSpacing;
        }

        private float GetTurn(int index, RoutePose pose)
        {
            Vector3 nextForward = _route.Evaluate(GetModuleDistance(index) + TurnLookAhead).Forward;
            return Vector3.Cross(pose.Forward, nextForward).y;
        }
    }
}
