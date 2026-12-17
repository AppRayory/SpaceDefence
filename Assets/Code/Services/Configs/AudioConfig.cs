using System;
using System.Collections.Generic;
using SpaceDefence.Audio;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [Serializable]
    public sealed class SoundEntry
    {
        public SoundId Id;
        public AudioClip Clip;

        [Range(0f, 1f)]
        public float Volume = 0.5f;

        [Tooltip("Random pitch change, plus or minus.")]
        [Range(0f, 0.5f)]
        public float PitchSpread;

        [Tooltip("The sound is skipped if it played less than this many seconds ago.")]
        [Min(0f)]
        public float MinInterval;
    }

    [CreateAssetMenu(menuName = "SpaceDefence/Audio Config", fileName = CONFIG_NAME)]
    public sealed class AudioConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "AudioConfig";

        [SerializeField] private SoundEntry[] _entries = Array.Empty<SoundEntry>();

        public IReadOnlyList<SoundEntry> Entries => _entries;
    }
}
