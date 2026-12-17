using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.PlayerInput;
using SpaceDefence.Turret;
using SpaceDefence.UI;
using SpaceDefence.Updater;

namespace SpaceDefence.GameStates
{
    public sealed class PlayLevelState : IGameState
    {
        private readonly IUpdaterService _updater;
        private readonly ILevelInputService _input;
        private readonly IChainSpawnService _chain;
        private readonly ITurretService _turret;
        private readonly IUIService _uiService;
        private readonly LevelConfig _levelConfig;
        private bool _wasTouched;

        public GameStateTypes StateType => GameStateTypes.PlayLevelState;

        public PlayLevelState(
            IUpdaterService updater,
            ILevelInputService input,
            IChainSpawnService chain,
            ITurretService turret,
            IUIService uiService,
            LevelConfig levelConfig)
        {
            _updater = updater;
            _input = input;
            _chain = chain;
            _turret = turret;
            _uiService = uiService;
            _levelConfig = levelConfig;
        }

        public void OnStarted()
        {
            _uiService.HideView(UIViewTypes.Loading);
            _uiService.ShowView(UIViewTypes.Hud);
            _input.SetEnabled(true);
            _turret.SetActive(true);
            _updater.SetRunning(true);

            if (_wasTouched || !_levelConfig.WaitForFirstTouch)
            {
                _chain.SetMoving(true);
                return;
            }

            _uiService.ShowView(UIViewTypes.Hint);
            _input.HoldStarted += OnFirstTouch;
        }

        public void OnFinished()
        {
            _input.HoldStarted -= OnFirstTouch;
            _uiService.HideView(UIViewTypes.Hint);
            _updater.SetRunning(false);
            _turret.SetActive(false);
            _chain.SetMoving(false);
            _input.SetEnabled(false);
        }

        public bool CanSwitchState(GameStateTypes newState)
        {
            return newState == GameStateTypes.LevelResultState;
        }

        private void OnFirstTouch()
        {
            _wasTouched = true;
            _input.HoldStarted -= OnFirstTouch;
            _uiService.HideView(UIViewTypes.Hint);
            _chain.SetMoving(true);
        }
    }
}
