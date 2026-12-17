using System.Collections.Generic;
using SpaceDefence.Configs;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Chain
{
    public sealed class ModuleObjectPool
    {
        private readonly DiContainer _container;
        private readonly ModulesConfig _modulesConfig;
        private readonly Transform _root;
        private readonly Dictionary<ModuleType, Stack<ModuleInstance>> _available = new Dictionary<ModuleType, Stack<ModuleInstance>>();

        public ModuleObjectPool(DiContainer container, ModulesConfig modulesConfig, Transform root)
        {
            _container = container;
            _modulesConfig = modulesConfig;
            _root = root;
        }

        public void Prewarm()
        {
            foreach (ModuleSetup setup in _modulesConfig.Entries)
            {
                Stack<ModuleInstance> stack = new Stack<ModuleInstance>(setup.PrewarmCount);
                _available[setup.Type] = stack;

                for (int index = 0; index < setup.PrewarmCount; index++)
                    stack.Push(CreateNew(setup));
            }
        }

        public ModuleInstance Rent(ModuleType type)
        {
            Stack<ModuleInstance> stack = _available[type];
            return stack.Count > 0 ? stack.Pop() : CreateNew(_modulesConfig.GetSetup(type));
        }

        public void Return(ModuleInstance module)
        {
            _available[module.Setup.Type].Push(module);
        }

        private ModuleInstance CreateNew(ModuleSetup setup)
        {
            ModuleInstance module = _container.InstantiatePrefabForComponent<ModuleInstance>(setup.Prefab, _root);
            module.gameObject.SetActive(false);
            return module;
        }
    }
}
