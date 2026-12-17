namespace SpaceDefence.Configs
{
    public interface IConfigsLoadingService
    {
        ConfigsContainer Configs { get; }

        void LoadConfigs();
    }
}
