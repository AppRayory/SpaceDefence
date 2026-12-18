using System.Collections.Generic;
using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Environment;
using SpaceDefence.Feedback;
using SpaceDefence.GameStates;
using SpaceDefence.Outcome;
using SpaceDefence.PlayerInput;
using SpaceDefence.Projectiles;
using SpaceDefence.Route;
using SpaceDefence.Turret;
using SpaceDefence.Updater;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Installers
{
    public sealed class LevelSceneInstaller : MonoInstaller
    {
        private static readonly GameStateTypes[] LevelStates =
        {
            GameStateTypes.InitializeState,
            GameStateTypes.ChainSpawnState,
            GameStateTypes.PlayLevelState,
            GameStateTypes.LevelResultState,
            GameStateTypes.UpgradeState,
        };

        [SerializeField] private LevelMonoServicesSettings _monoServices;

        private IGameStatesService _gameStates;
        private IConfigsLoadingService _configsLoadingService;

        [Inject]
        private void Construct(IGameStatesService gameStates, IConfigsLoadingService configsLoadingService)
        {
            _gameStates = gameStates;
            _configsLoadingService = configsLoadingService;
        }

        public override void InstallBindings()
        {
            InstallConfigs(_configsLoadingService.Configs);
            InstallSceneReferences();
            InstallServices();
            InstallStates();
        }

        public override void Start()
        {
            base.Start();
            _gameStates.RegisterStates(Container.ResolveAll<IGameState>());
            _gameStates.SetDefaultState(GameStateTypes.InitializeState);
        }

        private void OnDestroy()
        {
            _gameStates.UnregisterStates(LevelStates);
        }

        private void InstallConfigs(ConfigsContainer configs)
        {
            Container.BindInstance(configs.Level);
            Container.BindInstance(configs.Modules);
            Container.BindInstance(configs.Turret);
            Container.BindInstance(configs.Projectiles);
            Container.BindInstance(configs.Upgrades);
        }

        private void InstallSceneReferences()
        {
            Container.BindInstance(_monoServices.CameraView);
            Container.BindInstance(_monoServices.CameraView.Camera);
            Container.BindInstance(_monoServices.ModulesRoot).WithId(ChainSpawnService.RootId);
            Container.BindInstance(_monoServices.ProjectilesRoot).WithId(ProjectileService.RootId);
            Container.Bind<IReadOnlyList<ObstacleView>>().FromInstance(_monoServices.Obstacles);
            Container.BindInstance(new LevelAnchors(
                _monoServices.TurretView.transform.position,
                _monoServices.CameraView.transform.position,
                _monoServices.TurretView.GetBarrelOffsets()));
        }

        private void InstallServices()
        {
            Container.BindInterfacesTo<UpdaterService>().FromInstance(_monoServices.UpdaterService).AsSingle();
            Container.BindInterfacesTo<RouteService>().AsSingle();
            Container.BindInterfacesTo<WaveService>().AsSingle();
            Container.BindInterfacesTo<UpgradeService>().AsSingle();
            Container.Bind<AimProjector>().AsSingle();
            Container.BindInterfacesAndSelfTo<LevelInputService>().AsSingle();
            Container.BindInterfacesAndSelfTo<ChainSpawnService>().AsSingle();
            Container.BindInterfacesTo<ModuleHitResolver>().AsSingle();
            Container.BindInterfacesTo<ObstacleHitResolver>().AsSingle();
            Container.BindInterfacesAndSelfTo<ProjectileService>().AsSingle();
            Container.BindInterfacesAndSelfTo<TurretService>().AsSingle();
            Container.BindInterfacesAndSelfTo<LevelOutcomeService>().AsSingle();
            Container.BindInterfacesTo<LevelFeedbackService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<CoreInfrastructure>().AsSingle();
        }

        private void InstallStates()
        {
            Container.Bind<IGameState>().To<InitializeState>().AsCached();
            Container.Bind<IGameState>().To<ChainSpawnState>().AsCached();
            Container.Bind<IGameState>().To<PlayLevelState>().AsCached();
            Container.Bind<IGameState>().To<LevelResultState>().AsCached();
            Container.Bind<IGameState>().To<UpgradeState>().AsCached();
        }
    }
}
