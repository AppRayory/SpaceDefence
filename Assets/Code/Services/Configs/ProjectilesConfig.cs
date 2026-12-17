using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceDefence.Configs
{
    [CreateAssetMenu(menuName = "SpaceDefence/Projectiles Config", fileName = CONFIG_NAME)]
    public sealed class ProjectilesConfig : ScriptableObject
    {
        public const string CONFIG_NAME = "ProjectilesConfig";

        [SerializeField] private ProjectileSetup[] _entries = Array.Empty<ProjectileSetup>();

        public IReadOnlyList<ProjectileSetup> Entries => _entries;

        public ProjectileSetup GetSetup(ProjectileType type)
        {
            foreach (ProjectileSetup entry in _entries)
            {
                if (entry.Type == type)
                    return entry;
            }

            throw new KeyNotFoundException($"ProjectilesConfig has no entry for {type}.");
        }
    }
}
