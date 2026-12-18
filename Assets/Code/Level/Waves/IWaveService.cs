using SpaceDefence.Configs;

namespace SpaceDefence.Waves
{
    public interface IWaveService
    {
        bool IsLastWave { get; }
        WaveSetup CurrentWave { get; }

        void ResetRun();

        void AdvanceWave();
    }
}
