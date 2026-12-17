using SpaceDefence.Audio;

namespace SpaceDefence.Tests
{
    public sealed class FakeAudioService : IAudioService
    {
        public int StopCount { get; private set; }

        public void Play(SoundId id)
        {
        }

        public void StopAll()
        {
            StopCount++;
        }
    }
}
