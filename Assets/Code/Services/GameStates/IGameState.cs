namespace SpaceDefence.GameStates
{
    public interface IGameState
    {
        GameStateTypes StateType { get; }

        void OnStarted();

        void OnFinished();

        bool CanSwitchState(GameStateTypes newState);
    }
}
