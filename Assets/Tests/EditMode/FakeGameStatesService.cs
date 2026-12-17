using System.Collections.Generic;
using SpaceDefence.GameStates;

namespace SpaceDefence.Tests
{
    public sealed class FakeGameStatesService : IGameStatesService
    {
        public GameStateTypes CurrentState { get; private set; }

        public int SwitchCount { get; private set; }

        public void RegisterStates(IReadOnlyList<IGameState> states)
        {
        }

        public void UnregisterStates(params GameStateTypes[] stateTypes)
        {
        }

        public void SetDefaultState(GameStateTypes stateType)
        {
            CurrentState = stateType;
        }

        public bool SwitchState(GameStateTypes stateType)
        {
            CurrentState = stateType;
            SwitchCount++;
            return true;
        }
    }
}
