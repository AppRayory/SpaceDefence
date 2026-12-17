using System.Collections.Generic;

namespace MoonChain.GameStates
{
    public interface IGameStatesService
    {
        GameStateTypes CurrentState { get; }

        void RegisterStates(IReadOnlyList<IGameState> states);

        void UnregisterStates(params GameStateTypes[] stateTypes);

        void SetDefaultState(GameStateTypes stateType);

        bool SwitchState(GameStateTypes stateType);
    }
}
