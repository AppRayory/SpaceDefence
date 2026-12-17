using SpaceDefence.Updater;

namespace SpaceDefence.Tests
{
    public sealed class RecordingUpdatable : IUpdatable
    {
        public int StepCount { get; private set; }
        public float TotalTime { get; private set; }
        public float LongestStep { get; private set; }

        public void OnUpdate(float deltaTime)
        {
            StepCount++;
            TotalTime += deltaTime;
            LongestStep = deltaTime > LongestStep ? deltaTime : LongestStep;
        }
    }
}
