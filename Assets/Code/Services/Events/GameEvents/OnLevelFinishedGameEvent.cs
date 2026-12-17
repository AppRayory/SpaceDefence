namespace SpaceDefence.Events
{
    public readonly struct OnLevelFinishedGameEvent : IGameEventsData
    {
        public readonly bool IsVictory;

        public OnLevelFinishedGameEvent(bool isVictory)
        {
            IsVictory = isVictory;
        }
    }
}
