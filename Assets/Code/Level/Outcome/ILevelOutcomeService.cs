namespace SpaceDefence.Outcome
{
    public interface ILevelOutcomeService
    {
        bool IsFinished { get; }

        bool IsVictory { get; }
    }
}
