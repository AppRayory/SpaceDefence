using SpaceDefence.Configs;

namespace SpaceDefence.Waves
{
    public sealed class WaveService : IWaveService
    {
        private readonly LevelConfig _levelConfig;
        private int _waveIndex;

        public bool IsLastWave => _waveIndex >= _levelConfig.Waves.Count - 1;
        public WaveSetup CurrentWave => _levelConfig.Waves[_waveIndex];

        public WaveService(LevelConfig levelConfig)
        {
            _levelConfig = levelConfig;
        }

        public void ResetRun()
        {
            _waveIndex = 0;
        }

        public void AdvanceWave()
        {
            if (!IsLastWave)
                _waveIndex++;
        }
    }
}
