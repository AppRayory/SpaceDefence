namespace SpaceDefence.Audio
{
    public interface IAudioService
    {
        void Play(SoundId id);

        void StopAll();
    }
}
