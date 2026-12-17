using System;
using System.Collections.Generic;
using SpaceDefence.Vfx;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [Serializable]
    public sealed class VfxEntry
    {
        public VfxId Id;
        public VfxInstance Prefab;

        [Min(0)]
        public int PrewarmCount = 2;
    }

    [CreateAssetMenu(menuName = "SpaceDefence/Vfx Config", fileName = CONFIG_NAME)]
    public sealed class VfxConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "VfxConfig";

        [SerializeField] private VfxEntry[] _entries = Array.Empty<VfxEntry>();

        public IReadOnlyList<VfxEntry> Entries => _entries;
    }
}
