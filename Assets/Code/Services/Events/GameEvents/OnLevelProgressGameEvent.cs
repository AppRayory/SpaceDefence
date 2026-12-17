namespace SpaceDefence.Events
{
    public readonly struct OnLevelProgressGameEvent : IGameEventsData
    {
        public readonly float Progress;
        public readonly float Danger;

        public OnLevelProgressGameEvent(float progress, float danger)
        {
            Progress = progress;
            Danger = danger;
        }
    }
}
