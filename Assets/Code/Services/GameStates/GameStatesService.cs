using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.GameStates
{
    public sealed class GameStatesService : IGameStatesService
    {
        private readonly Dictionary<GameStateTypes, IGameState> _states = new Dictionary<GameStateTypes, IGameState>();
        private IGameState _currentState;

        public GameStateTypes CurrentState { get; private set; }

        public void RegisterStates(IReadOnlyList<IGameState> states)
        {
            foreach (IGameState state in states)
                _states[state.StateType] = state;
        }

        public void UnregisterStates(params GameStateTypes[] stateTypes)
        {
            foreach (GameStateTypes stateType in stateTypes)
            {
                if (!_states.TryGetValue(stateType, out IGameState state))
                    continue;

                if (_currentState == state)
                    _currentState = null;

                _states.Remove(stateType);
            }
        }

        public void SetDefaultState(GameStateTypes stateType)
        {
            StartState(stateType);
        }

        public bool SwitchState(GameStateTypes stateType)
        {
            if (_currentState == null || !_currentState.CanSwitchState(stateType))
            {
                Debug.LogWarning($"GameStatesService: transition {CurrentState} -> {stateType} is not allowed.");
                return false;
            }

            StartState(stateType);
            return true;
        }

        private void StartState(GameStateTypes stateType)
        {
            IGameState nextState = _states[stateType];
            _currentState?.OnFinished();
            _currentState = nextState;
            CurrentState = stateType;
            nextState.OnStarted();
        }
    }
}
