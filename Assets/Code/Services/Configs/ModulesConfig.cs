using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [CreateAssetMenu(menuName = "SpaceDefence/Modules Config", fileName = CONFIG_NAME)]
    public sealed class ModulesConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "ModulesConfig";

        [SerializeField] private ModuleSetup[] _entries = Array.Empty<ModuleSetup>();

        public IReadOnlyList<ModuleSetup> Entries => _entries;

        public ModuleSetup GetSetup(ModuleType type)
        {
            foreach (ModuleSetup entry in _entries)
            {
                if (entry.Type == type)
                    return entry;
            }

            throw new KeyNotFoundException($"ModulesConfig has no entry for {type}.");
        }
    }
}
