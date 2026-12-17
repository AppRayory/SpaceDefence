namespace SpaceDefence.Updater
{
    public interface IUpdaterService
    {
        void Register(IUpdatable updatable);

        void SetRunning(bool isRunning);
    }
}
