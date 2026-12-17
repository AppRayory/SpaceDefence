using System;
using System.Collections.Generic;
using SpaceDefence.Configs;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace SpaceDefence.Audio
{
    public sealed class AudioService : MonoBehaviour, IAudioService
    {
        [SerializeField] private AudioSource[] _sources = Array.Empty<AudioSource>();

        private readonly Dictionary<SoundId, float> _lastPlayTimes = new Dictionary<SoundId, float>();
        private IConfigsLoadingService _configsLoadingService;
        private int _nextSourceIndex;

        [Inject]
        private void Construct(IConfigsLoadingService configsLoadingService)
        {
            _configsLoadingService = configsLoadingService;
        }

        public void Play(SoundId id)
        {
            IReadOnlyList<SoundEntry> entries = _configsLoadingService.Configs.Audio.Entries;
            for (int index = 0; index < entries.Count; index++)
            {
                SoundEntry entry = entries[index];
                if (entry.Id == id)
                {
                    Play(entry);
                    return;
                }
            }
        }

        public void StopAll()
        {
            foreach (AudioSource source in _sources)
                source.Stop();

            _lastPlayTimes.Clear();
        }

        private void Play(SoundEntry entry)
        {
            if (_lastPlayTimes.TryGetValue(entry.Id, out float lastPlayTime) && Time.unscaledTime - lastPlayTime < entry.MinInterval)
                return;

            _lastPlayTimes[entry.Id] = Time.unscaledTime;
            AudioSource source = _sources[_nextSourceIndex];
            _nextSourceIndex = (_nextSourceIndex + 1) % _sources.Length;
            source.pitch = 1f + Random.Range(-entry.PitchSpread, entry.PitchSpread);
            source.PlayOneShot(entry.Clip, entry.Volume);
        }
    }
}
