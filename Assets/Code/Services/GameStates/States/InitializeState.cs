using SpaceDefence.Core;

namespace SpaceDefence.GameStates
{
    public sealed class InitializeState : IGameState
    {
        private readonly ICoreInfrastructure _coreInfrastructure;
        private readonly IGameStatesService _gameStates;

        public GameStateTypes StateType => GameStateTypes.InitializeState;

        public InitializeState(ICoreInfrastructure coreInfrastructure, IGameStatesService gameStates)
        {
            _coreInfrastructure = coreInfrastructure;
            _gameStates = gameStates;
        }

        public void OnStarted()
        {
            _coreInfrastructure.Initialize();
            _gameStates.SwitchState(GameStateTypes.ChainSpawnState);
        }

        public void OnFinished()
        {
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == GameStateTypes.ChainSpawnState;
        }
    }
}
