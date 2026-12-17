using System.Collections.Generic;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.Route;
using SpaceDefence.Updater;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Chain
{
    public sealed class ChainSpawnService : IChainSpawnService, IUpdatable
    {
        public const string RootId = "ModulesRoot";

        private const float TurnLookAhead = 1.2f;

        private readonly LevelConfig _levelConfig;
        private readonly ModulesConfig _modulesConfig;
        private readonly IRouteService _route;
        private readonly IEventsService _events;
        private readonly ModuleObjectPool _pool;
        private readonly List<ModuleInstance> _modules = new List<ModuleInstance>();
        private readonly List<ModuleInstance> _aliveModules = new List<ModuleInstance>();
        private readonly Queue<ModuleDamage> _pendingDamage = new Queue<ModuleDamage>();
        private float _headDistance;
        private bool _isMoving;

        public IReadOnlyList<ModuleInstance> Modules => _modules;
        public IReadOnlyList<ModuleInstance> AliveModules => _aliveModules;
        public float LeadDistance => _aliveModules.Count > 0 ? GetModuleDistance(_aliveModules[0].Index) : 0f;

        public ChainSpawnService(
            LevelConfig levelConfig,
            ModulesConfig modulesConfig,
            IRouteService route,
            IEventsService events,
            DiContainer container,
            [Inject(Id = RootId)] Transform root)
        {
            _levelConfig = levelConfig;
            _modulesConfig = modulesConfig;
            _route = route;
            _events = events;
            _pool = new ModuleObjectPool(container, modulesConfig, root);
        }

        public void Initialize()
        {
            _pool.Prewarm();
        }

        public void SpawnChain()
        {
            _headDistance = _levelConfig.StartHeadDistance;

            for (int index = 0; index < _levelConfig.Chain.Count; index++)
            {
                ModuleType type = _levelConfig.Chain[index];
                ModuleInstance module = _pool.Rent(type);
                RoutePose pose = _route.Evaluate(GetModuleDistance(index));
                module.Activate(index, _modulesConfig.GetSetup(type), pose, GetTurn(index, pose), _pool.Return);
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
            if (!_isMoving)
                return;

            _headDistance += _levelConfig.ChainSpeed * deltaTime;

            foreach (ModuleInstance module in _aliveModules)
            {
                RoutePose pose = _route.Evaluate(GetModuleDistance(module.Index));
                module.SetPose(pose, GetTurn(module.Index, pose));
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
            _pendingDamage.Enqueue(new ModuleDamage(neighbourIndex, source.Setup.NeighbourBlastDamage, direction, true));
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
