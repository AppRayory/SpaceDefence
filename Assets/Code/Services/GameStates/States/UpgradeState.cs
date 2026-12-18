using System.Collections.Generic;
using SpaceDefence.Events;
using SpaceDefence.Projectiles;
using SpaceDefence.UI;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;

namespace SpaceDefence.GameStates
{
    public sealed class UpgradeState : IGameState
    {
        private readonly IUpgradeService _upgrades;
        private readonly IWaveService _waves;
        private readonly IProjectileService _projectiles;
        private readonly IUIService _uiService;
        private readonly IEventsService _events;
        private readonly IGameStatesService _gameStates;

        public GameStateTypes StateType => GameStateTypes.UpgradeState;

        public UpgradeState(
            IUpgradeService upgrades,
            IWaveService waves,
            IProjectileService projectiles,
            IUIService uiService,
            IEventsService events,
            IGameStatesService gameStates)
        {
            _upgrades = upgrades;
            _waves = waves;
            _projectiles = projectiles;
            _uiService = uiService;
            _events = events;
            _gameStates = gameStates;
        }

        public void OnStarted()
        {
            _projectiles.DespawnAll();
            IReadOnlyList<UpgradeOffer> offers = _upgrades.CreateOffers();
            if (offers.Count == 0)
            {
                StartNextWave();
                return;
            }

            _events.AddListener<OnUpgradeChosenGameEvent>(OnUpgradeChosen);
            _events.SendMessage(new OnUpgradeOffersGameEvent(offers));
            _uiService.ShowView(UIViewTypes.Upgrade);
        }

        public void OnFinished()
        {
            _events.RemoveListener<OnUpgradeChosenGameEvent>(OnUpgradeChosen);
            _uiService.HideView(UIViewTypes.Upgrade);
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == GameStateTypes.ChainSpawnState;
        }

        private void OnUpgradeChosen(OnUpgradeChosenGameEvent message)
        {
            _upgrades.Apply(message.Id);
            StartNextWave();
        }

        private void StartNextWave()
        {
            _waves.AdvanceWave();
            _gameStates.SwitchState(GameStateTypes.ChainSpawnState);
        }
    }
}
