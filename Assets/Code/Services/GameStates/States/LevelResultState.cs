using SpaceDefence.Chain;
using SpaceDefence.Events;
using SpaceDefence.Outcome;
using SpaceDefence.Projectiles;
using SpaceDefence.UI;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;

namespace SpaceDefence.GameStates
{
    public sealed class LevelResultState : IGameState
    {
        private readonly ILevelOutcomeService _outcome;
        private readonly IProjectileService _projectiles;
        private readonly IChainSpawnService _chain;
        private readonly IUIService _uiService;
        private readonly IWaveService _waves;
        private readonly IUpgradeService _upgrades;
        private readonly IEventsService _events;
        private readonly IGameStatesService _gameStates;

        public GameStateTypes StateType => GameStateTypes.LevelResultState;

        public LevelResultState(
            ILevelOutcomeService outcome,
            IProjectileService projectiles,
            IChainSpawnService chain,
            IUIService uiService,
            IWaveService waves,
            IUpgradeService upgrades,
            IEventsService events,
            IGameStatesService gameStates)
        {
            _outcome = outcome;
            _projectiles = projectiles;
            _chain = chain;
            _uiService = uiService;
            _waves = waves;
            _upgrades = upgrades;
            _events = events;
            _gameStates = gameStates;
        }

        public void OnStarted()
        {
            _projectiles.DespawnAll();
            if (!_outcome.IsVictory)
            {
                _chain.ExplodeLead();
                _chain.PlayArrivalHop();
            }

            _events.AddListener<OnRestartRequestedGameEvent>(OnRestartRequested);
            _events.SendMessage(new OnLevelFinishedGameEvent(_outcome.IsVictory));
            _uiService.ShowView(UIViewTypes.Result);
        }

        public void OnFinished()
        {
            _events.RemoveListener<OnRestartRequestedGameEvent>(OnRestartRequested);
            _uiService.HideView(UIViewTypes.Result);
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == GameStateTypes.ChainSpawnState;
        }

        private void OnRestartRequested(OnRestartRequestedGameEvent message)
        {
            _waves.ResetRun();
            _upgrades.ResetRun();
            _gameStates.SwitchState(GameStateTypes.ChainSpawnState);
        }
    }
}
