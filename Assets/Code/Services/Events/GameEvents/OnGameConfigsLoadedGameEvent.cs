namespace SpaceDefence.Events
{
    public readonly struct OnGameConfigsLoadedGameEvent : IGameEventsData
    {
        public readonly bool IsSuccess;

        public OnGameConfigsLoadedGameEvent(bool isSuccess)
        {
            IsSuccess = isSuccess;
        }
    }
}
