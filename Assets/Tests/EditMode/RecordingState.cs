using SpaceDefence.GameStates;

namespace SpaceDefence.Tests
{
    public sealed class RecordingState : IGameState
    {
        private readonly GameStateTypes _nextState;

        public GameStateTypes StateType { get; }
        public int StartedCount { get; private set; }
        public int FinishedCount { get; private set; }

        public RecordingState(GameStateTypes stateType, GameStateTypes nextState)
        {
            StateType = stateType;
            _nextState = nextState;
        }

        public void OnStarted()
        {
            StartedCount++;
        }

        public void OnFinished()
        {
            FinishedCount++;
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == _nextState;
        }
    }
}
