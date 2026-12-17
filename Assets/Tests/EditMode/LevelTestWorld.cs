using System;
using System.Collections.Generic;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Events;
using SpaceDefence.GameStates;
using SpaceDefence.Outcome;
using SpaceDefence.Projectiles;
using SpaceDefence.Route;
using UnityEditor;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace SpaceDefence.Tests
{
    public sealed class LevelTestWorld : IDisposable
    {
        private readonly GameObject _modulesRoot = new GameObject("ModulesRoot");
        private readonly GameObject _projectilesRoot = new GameObject("ProjectilesRoot");

        public readonly LevelConfig LevelConfig = LoadConfig<LevelConfig>(LevelConfig.CONFIG_NAME);
        public readonly EventsService Events = new EventsService();
        public readonly FakeGameStatesService GameStates = new FakeGameStatesService();
        public readonly RouteService Route;
        public readonly ChainSpawnService Chain;
        public readonly ModuleHitResolver HitResolver;
        public readonly ProjectileService Projectiles;
        public readonly LevelOutcomeService Outcome;
        public readonly List<int> DestroyedIndices = new List<int>();

        public Transform ModulesRoot => _modulesRoot.transform;
        public Transform ProjectilesRoot => _projectilesRoot.transform;

        public LevelTestWorld()
        {
            DiContainer container = new DiContainer();
            container.BindInstance(new LevelAnchors(new Vector3(1f, 0f, -5.6f), new Vector3(0f, 9.6f, -14.6f)));

            Route = new RouteService(LevelConfig);
            ModulesConfig modulesConfig = LoadConfig<ModulesConfig>(ModulesConfig.CONFIG_NAME);
            ProjectilesConfig projectilesConfig = LoadConfig<ProjectilesConfig>(ProjectilesConfig.CONFIG_NAME);
            Chain = new ChainSpawnService(LevelConfig, modulesConfig, Route, Events, container, _modulesRoot.transform);
            HitResolver = new ModuleHitResolver(Chain);
            Projectiles = new ProjectileService(projectilesConfig, HitResolver, Chain, container, _projectilesRoot.transform);
            Outcome = new LevelOutcomeService(Chain, Route, LevelConfig, Events, GameStates);

            Events.AddListener<OnModuleDestroyedGameEvent>(OnModuleDestroyed);
            Chain.Initialize();
            Projectiles.Initialize();
            Chain.SpawnChain();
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
