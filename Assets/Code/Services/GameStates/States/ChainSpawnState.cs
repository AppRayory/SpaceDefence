using SpaceDefence.Chain;
using SpaceDefence.Core;
using SpaceDefence.Events;
using SpaceDefence.Turret;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;

namespace SpaceDefence.GameStates
{
    public sealed class ChainSpawnState : IGameState
    {
        private readonly ICoreInfrastructure _coreInfrastructure;
        private readonly IChainSpawnService _chain;
        private readonly ITurretService _turret;
        private readonly IWaveService _waves;
        private readonly IUpgradeService _upgrades;
        private readonly IEventsService _events;
        private readonly IGameStatesService _gameStates;

        public GameStateTypes StateType => GameStateTypes.ChainSpawnState;

        public ChainSpawnState(
            ICoreInfrastructure coreInfrastructure,
            IChainSpawnService chain,
            ITurretService turret,
            IWaveService waves,
            IUpgradeService upgrades,
            IEventsService events,
            IGameStatesService gameStates)
        {
            _coreInfrastructure = coreInfrastructure;
            _chain = chain;
            _turret = turret;
            _waves = waves;
            _upgrades = upgrades;
            _events = events;
            _gameStates = gameStates;
        }

        public void OnStarted()
        {
            _coreInfrastructure.ResetLevel();
            _upgrades.RefillShield();
            _chain.SpawnChain();
            _turret.AimAt(_chain.AliveModules[0].Position);
            _events.SendMessage(new OnLevelStartedGameEvent());
            _gameStates.SwitchState(GameStateTypes.PlayLevelState);
        }

        public void OnFinished()
        {
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == GameStateTypes.PlayLevelState;
        }
    }
}
