using SpaceDefence.Chain;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using SpaceDefence.GameStates;
using SpaceDefence.Route;
using SpaceDefence.Updater;
using SpaceDefence.Upgrades;
using SpaceDefence.Waves;
using UnityEngine;

namespace SpaceDefence.Outcome
{
    public sealed class LevelOutcomeService : ILevelOutcomeService, IUpdatable
    {
        private const float AlarmInterval = 1f;

        private readonly IChainSpawnService _chain;
        private readonly IRouteService _route;
        private readonly LevelConfig _levelConfig;
        private readonly IEventsService _events;
        private readonly IGameStatesService _gameStates;
        private readonly IWaveService _waves;
        private readonly IUpgradeService _upgrades;
        private float _alarmCooldown;

        public bool IsFinished { get; private set; }
        public bool IsVictory { get; private set; }

        public LevelOutcomeService(
            IChainSpawnService chain,
            IRouteService route,
            LevelConfig levelConfig,
            IEventsService events,
            IGameStatesService gameStates,
            IWaveService waves,
            IUpgradeService upgrades)
        {
            _chain = chain;
            _route = route;
            _levelConfig = levelConfig;
            _events = events;
            _gameStates = gameStates;
            _waves = waves;
            _upgrades = upgrades;
        }

        public void ResetOutcome()
        {
            IsFinished = false;
            IsVictory = false;
            _alarmCooldown = 0f;
        }

        public void OnUpdate(float deltaTime)
        {
            if (IsFinished)
                return;

            if (_chain.AliveModules.Count == 0)
            {
                if (_waves.IsLastWave)
                    Finish(true);
                else
                    ClearWave();

                return;
            }

            float remainingDistance = _route.ReactorDistance - _chain.LeadDistance;
            float danger = Mathf.InverseLerp(_levelConfig.DangerStartDistance, _levelConfig.DangerFullDistance, remainingDistance);
            float progress = Mathf.Clamp01(_chain.LeadDistance / _route.ReactorDistance);
            _events.SendMessage(new OnLevelProgressGameEvent(progress, danger));

            if (remainingDistance <= 0f)
            {
                if (_upgrades.TryUseShield())
                    _chain.ExplodeLead();
                else
                    Finish(false);

                return;
            }

            UpdateAlarm(danger, deltaTime);
        }

        private void UpdateAlarm(float danger, float deltaTime)
        {
            _alarmCooldown -= deltaTime;
            if (danger <= 0f || _alarmCooldown > 0f)
                return;

            _alarmCooldown = AlarmInterval;
            _events.SendMessage(new OnReactorAlarmGameEvent());
        }

        private void ClearWave()
        {
            IsFinished = true;
            _events.SendMessage(new OnLevelProgressGameEvent(0f, 0f));
            _gameStates.SwitchState(GameStateTypes.UpgradeState);
        }

        private void Finish(bool isVictory)
        {
            IsFinished = true;
            IsVictory = isVictory;
            if (isVictory)
                _events.SendMessage(new OnLevelProgressGameEvent(0f, 0f));

            _gameStates.SwitchState(GameStateTypes.LevelResultState);
        }
    }
}
