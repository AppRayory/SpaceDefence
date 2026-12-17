namespace SpaceDefence.Events
{
    public readonly struct OnShotFiredGameEvent : IGameEventsData
    {
        public readonly int BarrelIndex;

        public OnShotFiredGameEvent(int barrelIndex)
        {
            BarrelIndex = barrelIndex;
        }
    }
}
