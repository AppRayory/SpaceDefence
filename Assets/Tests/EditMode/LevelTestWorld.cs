using System;
using System.Collections.Generic;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Environment;
using SpaceDefence.Events;
using SpaceDefence.GameStates;
using SpaceDefence.Outcome;
using SpaceDefence.PlayerInput;
using SpaceDefence.Projectiles;
using SpaceDefence.Route;
using SpaceDefence.Turret;
using SpaceDefence.Updater;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;
using UnityEditor;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace SpaceDefence.Tests
{
    public sealed class LevelTestWorld : IDisposable
    {
        private const float EntryTime = 60f;

        private readonly GameObject _modulesRoot = new GameObject("ModulesRoot");
        private readonly GameObject _projectilesRoot = new GameObject("ProjectilesRoot");
        private readonly GameObject _systemsRoot = new GameObject("SystemsRoot");

        public readonly LevelConfig LevelConfig = LoadConfig<LevelConfig>(LevelConfig.CONFIG_NAME);
        public readonly EventsService Events = new EventsService();
        public readonly FakeGameStatesService GameStates = new FakeGameStatesService();
        public readonly FakeAudioService Audio = new FakeAudioService();
        public readonly RouteService Route;
        public readonly UpgradesConfig UpgradesConfig = LoadConfig<UpgradesConfig>(UpgradesConfig.CONFIG_NAME);
        public readonly TurretConfig TurretConfig = LoadConfig<TurretConfig>(TurretConfig.CONFIG_NAME);
        public readonly WaveService Waves;
        public readonly UpgradeService Upgrades;
        public readonly ChainSpawnService Chain;
        public readonly ModuleHitResolver HitResolver;
        public readonly ObstacleHitResolver ObstacleResolver;
        public readonly ProjectileService Projectiles;
        public readonly LevelOutcomeService Outcome;
        public readonly UpdaterService Updater;
        public readonly CoreInfrastructure Core;
        public readonly List<int> DestroyedIndices = new List<int>();
        public readonly List<ObstacleView> Obstacles = new List<ObstacleView>();

        public Transform ModulesRoot => _modulesRoot.transform;
        public Transform ProjectilesRoot => _projectilesRoot.transform;

        public LevelTestWorld()
        {
            DiContainer container = new DiContainer();
            LevelAnchors anchors = new LevelAnchors(new Vector3(1f, 0f, -5.6f), new Vector3(0f, 9.6f, -14.6f), new[] { -0.24f, 0.24f });
            container.BindInstance(anchors);

            Route = new RouteService(LevelConfig);
            ModulesConfig modulesConfig = LoadConfig<ModulesConfig>(ModulesConfig.CONFIG_NAME);
            ProjectilesConfig projectilesConfig = LoadConfig<ProjectilesConfig>(ProjectilesConfig.CONFIG_NAME);
            Waves = new WaveService(LevelConfig);
            Upgrades = new UpgradeService(UpgradesConfig);
            Chain = new ChainSpawnService(LevelConfig, modulesConfig, Route, Waves, Upgrades, Events, container, _modulesRoot.transform);
            HitResolver = new ModuleHitResolver(Chain);
            ObstacleResolver = new ObstacleHitResolver(Obstacles);
            Projectiles = new ProjectileService(projectilesConfig, UpgradesConfig, HitResolver, ObstacleResolver, Chain, Upgrades, Events, container, _projectilesRoot.transform);
            Outcome = new LevelOutcomeService(Chain, Route, LevelConfig, Events, GameStates, Waves, Upgrades);

            Events.AddListener<OnModuleDestroyedGameEvent>(OnModuleDestroyed);
            Updater = _systemsRoot.AddComponent<UpdaterService>();
            LevelInputService input = new LevelInputService();
            AimProjector aimProjector = new AimProjector(_systemsRoot.AddComponent<Camera>(), TurretConfig);
            TurretService turret = new TurretService(TurretConfig, UpgradesConfig, anchors, aimProjector, input, Projectiles, HitResolver, ObstacleResolver, Upgrades, Events);
            Core = new CoreInfrastructure(Updater, input, Chain, turret, Projectiles, Outcome, new FakeVfxService(), Audio);

            Core.Initialize();
            Chain.SpawnChain();
            FinishEntry();
        }

        public void FinishEntry()
        {
            Chain.OnUpdate(EntryTime);
        }

        public void StartWave(int waveIndex)
        {
            Waves.ResetRun();
            for (int wave = 0; wave < waveIndex; wave++)
                Waves.AdvanceWave();

            Chain.DespawnAll();
            Chain.SpawnChain();
            FinishEntry();
        }

        public void DestroyAll()
        {
            foreach (ModuleInstance module in Chain.Modules)
                Damage(module.Index, module.MaxHitPoints);
        }

        public void Damage(int index, int amount)
        {
            ModuleInstance module = Chain.Modules[index];
            Chain.ApplyDamage(module, module.SpawnVersion, amount, Vector3.forward);
        }

        public void MoveLeadTo(float distance)
        {
            Chain.SetMoving(true);
            Chain.OnUpdate((distance - Chain.LeadDistance) / LevelConfig.ChainSpeed);
        }

        public void Dispose()
        {
            Object.DestroyImmediate(_modulesRoot);
            Object.DestroyImmediate(_projectilesRoot);
            Object.DestroyImmediate(_systemsRoot);
        }

        private void OnModuleDestroyed(OnModuleDestroyedGameEvent message)
        {
            DestroyedIndices.Add(message.Index);
        }

        private static T LoadConfig<T>(string configName) where T : ScriptableObject
        {
            return AssetDatabase.LoadAssetAtPath<T>($"Assets/Configs/{configName}.asset");
        }
    }
}
