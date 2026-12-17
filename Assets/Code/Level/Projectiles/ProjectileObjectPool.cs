using System.Collections.Generic;
using SpaceDefence.Configs;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Projectiles
{
    public sealed class ProjectileObjectPool
    {
        private readonly DiContainer _container;
        private readonly Transform _root;
        private readonly Dictionary<ProjectileType, Stack<ProjectileInstance>> _available = new Dictionary<ProjectileType, Stack<ProjectileInstance>>();

        public ProjectileObjectPool(DiContainer container, Transform root)
        {
            _container = container;
            _root = root;
        }

        public void Prewarm(ProjectileSetup setup)
        {
            Stack<ProjectileInstance> stack = new Stack<ProjectileInstance>(setup.PrewarmCount);
            _available[setup.Type] = stack;

            for (int index = 0; index < setup.PrewarmCount; index++)
                stack.Push(CreateNew(setup));
        }

        public ProjectileInstance Rent(ProjectileSetup setup)
        {
            Stack<ProjectileInstance> stack = _available[setup.Type];
            return stack.Count > 0 ? stack.Pop() : CreateNew(setup);
        }

        public void Return(ProjectileInstance projectile)
        {
            projectile.gameObject.SetActive(false);
            _available[projectile.LaunchData.Setup.Type].Push(projectile);
        }

        private ProjectileInstance CreateNew(ProjectileSetup setup)
        {
            ProjectileInstance projectile = _container.InstantiatePrefabForComponent<ProjectileInstance>(setup.Prefab, _root);
            projectile.gameObject.SetActive(false);
            return projectile;
        }
    }
}
