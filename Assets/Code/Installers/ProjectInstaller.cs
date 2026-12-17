using SpaceDefence.Audio;
using SpaceDefence.Configs;
using SpaceDefence.Content;
using SpaceDefence.Events;
using SpaceDefence.GameStates;
using SpaceDefence.Scenes;
using SpaceDefence.UI;
using SpaceDefence.Vfx;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Installers
{
    public sealed class ProjectInstaller : MonoInstaller
    {
        [SerializeField] private ProjectMonoServicesSettings _monoServices;
        [SerializeField, Min(30)] private int _targetFrameRate = 60;

        public override void InstallBindings()
        {
            Container.BindInterfacesTo<EventsService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<AddressablesContentLoadingService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<ConfigsLoadingService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<SceneLoadingService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<GameStatesService>().AsSingle().NonLazy();

            Container.BindInstance(_monoServices.VfxRoot).WithId(VfxService.RootId);
            Container.BindInterfacesTo<VfxService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<UIService>().FromInstance(_monoServices.UIService).AsSingle();
            Container.BindInterfacesTo<AudioService>().FromInstance(_monoServices.AudioService).AsSingle();

            Container.Bind<IGameState>().To<BootstrapState>().AsCached();
        }

        public override void Start()
        {
            base.Start();
            Application.targetFrameRate = _targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            IGameStatesService gameStates = Container.Resolve<IGameStatesService>();
            gameStates.RegisterStates(Container.ResolveAll<IGameState>());
            gameStates.SetDefaultState(GameStateTypes.BootstrapState);
        }
    }
}
