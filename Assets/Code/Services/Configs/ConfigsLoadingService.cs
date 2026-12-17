using MoonChain.Content;
using MoonChain.Events;

namespace MoonChain.Configs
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
