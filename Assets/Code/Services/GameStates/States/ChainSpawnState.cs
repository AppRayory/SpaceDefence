using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Core;
using SpaceDefence.Events;
using SpaceDefence.Turret;

namespace SpaceDefence.GameStates
{
    public sealed class ChainSpawnState : IGameState
    {
        private readonly ICoreInfrastructure _coreInfrastructure;
        private readonly IChainSpawnService _chain;
        private readonly ITurretService _turret;
        private readonly LevelConfig _levelConfig;
        private readonly IEventsService _events;
        private readonly IGameStatesService _gameStates;

        public GameStateTypes StateType => GameStateTypes.ChainSpawnState;

        public ChainSpawnState(
            ICoreInfrastructure coreInfrastructure,
            IChainSpawnService chain,
            ITurretService turret,
            LevelConfig levelConfig,
            IEventsService events,
            IGameStatesService gameStates)
        {
            _coreInfrastructure = coreInfrastructure;
            _chain = chain;
            _turret = turret;
            _levelConfig = levelConfig;
            _events = events;
            _gameStates = gameStates;
        }

        public void OnStarted()
        {
            _coreInfrastructure.ResetLevel();
            _chain.SpawnChain();
            _turret.AimAt(_chain.AliveModules[0].Position);
            _events.SendMessage(new OnLevelStartedGameEvent(_levelConfig.Chain));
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
