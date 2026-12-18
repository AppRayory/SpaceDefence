using System;
using SpaceDefence.Content;
using UnityEngine;

namespace SpaceDefence.Configs
{
    public sealed class ConfigsFacade
    {
        private readonly IContentLoadingService _contentLoadingService;
        private readonly ConfigsContainer _container;
        private Action<bool> _onCompleted;
        private int _pendingCount;
        private bool _hasFailed;

        public ConfigsFacade(IContentLoadingService contentLoadingService, ConfigsContainer container)
        {
            _contentLoadingService = contentLoadingService;
            _container = container;
        }

        public void LoadConfigs(Action<bool> onCompleted)
        {
            _onCompleted = onCompleted;
            _hasFailed = false;
            _pendingCount = 7;

            Load<LevelConfig>(LevelConfig.CONFIG_NAME, config => _container.Level = config);
            Load<ModulesConfig>(ModulesConfig.CONFIG_NAME, config => _container.Modules = config);
            Load<TurretConfig>(TurretConfig.CONFIG_NAME, config => _container.Turret = config);
            Load<ProjectilesConfig>(ProjectilesConfig.CONFIG_NAME, config => _container.Projectiles = config);
            Load<VfxConfig>(VfxConfig.CONFIG_NAME, config => _container.Vfx = config);
            Load<AudioConfig>(AudioConfig.CONFIG_NAME, config => _container.Audio = config);
            Load<UpgradesConfig>(UpgradesConfig.CONFIG_NAME, config => _container.Upgrades = config);
        }

        private void Load<T>(string key, Action<T> assign) where T : ScriptableObject
        {
            _contentLoadingService.LoadAsync<T>(
                key,
                config =>
                {
                    assign.Invoke(config);
                    CompleteOne();
                },
                () =>
                {
                    _hasFailed = true;
                    CompleteOne();
                });
        }

        private void CompleteOne()
        {
            _pendingCount--;
            if (_pendingCount == 0)
                _onCompleted.Invoke(!_hasFailed);
        }
    }
}
