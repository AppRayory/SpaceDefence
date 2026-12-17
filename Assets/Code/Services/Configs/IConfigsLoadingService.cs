namespace MoonChain.Configs
{
    public interface IConfigsLoadingService
    {
        ConfigsContainer Configs { get; }

        void LoadConfigs();
    }
}
