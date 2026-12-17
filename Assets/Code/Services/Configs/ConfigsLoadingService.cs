using SpaceDefence.Content;
using SpaceDefence.Events;

namespace SpaceDefence.Configs
{
    public sealed class ConfigsLoadingService : IConfigsLoadingService
    {
        private readonly IEventsService _events;
        private readonly ConfigsFacade _facade;

        public ConfigsContainer Configs { get; } = new ConfigsContainer();

        public ConfigsLoadingService(IContentLoadingService contentLoadingService, IEventsService events)
        {
            _events = events;
            _facade = new ConfigsFacade(contentLoadingService, Configs);
        }

        public void LoadConfigs()
        {
            _facade.LoadConfigs(isSuccess => _events.SendMessage(new OnGameConfigsLoadedGameEvent(isSuccess)));
        }
    }
}
