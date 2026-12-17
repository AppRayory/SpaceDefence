using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.Scenes;
using SpaceDefence.UI;

namespace SpaceDefence.GameStates
{
    public sealed class BootstrapState : IGameState
    {
        private readonly IConfigsLoadingService _configsLoadingService;
        private readonly ISceneLoadingService _sceneLoadingService;
        private readonly IUIService _uiService;
        private readonly IEventsService _events;

        public GameStateTypes StateType => GameStateTypes.BootstrapState;

        public BootstrapState(
            IConfigsLoadingService configsLoadingService,
            ISceneLoadingService sceneLoadingService,
            IUIService uiService,
            IEventsService events)
        {
            _configsLoadingService = configsLoadingService;
            _sceneLoadingService = sceneLoadingService;
            _uiService = uiService;
            _events = events;
        }

        public void OnStarted()
        {
            _events.AddListener<OnGameConfigsLoadedGameEvent>(OnConfigsLoaded);
            _uiService.ShowView(UIViewTypes.Loading);
            _configsLoadingService.LoadConfigs();
        }

        public void OnFinished()
        {
            _events.RemoveListener<OnGameConfigsLoadedGameEvent>(OnConfigsLoaded);
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == GameStateTypes.InitializeState;
        }

        private void OnConfigsLoaded(OnGameConfigsLoadedGameEvent message)
        {
            if (message.IsSuccess)
                _sceneLoadingService.LoadScene(ScenesTypes.LevelScene);
        }
    }
}
