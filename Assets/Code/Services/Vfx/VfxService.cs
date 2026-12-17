using System;
using System.Collections.Generic;
using SpaceDefence.Configs;
using SpaceDefence.Events;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Vfx
{
    public sealed class VfxService : IVfxService, IInitializable, IDisposable
    {
        public const string RootId = "VfxRoot";

        private readonly IConfigsLoadingService _configsLoadingService;
        private readonly IEventsService _events;
        private readonly DiContainer _container;
        private readonly Transform _root;
        private readonly Dictionary<VfxId, VfxEntry> _entries = new Dictionary<VfxId, VfxEntry>();
        private readonly Dictionary<VfxId, Stack<VfxInstance>> _pools = new Dictionary<VfxId, Stack<VfxInstance>>();
        private readonly List<VfxInstance> _active = new List<VfxInstance>();
        private readonly Action<VfxInstance> _release;

        public VfxService(
            IConfigsLoadingService configsLoadingService,
            IEventsService events,
            DiContainer container,
            [Inject(Id = RootId)] Transform root)
        {
            _configsLoadingService = configsLoadingService;
            _events = events;
            _container = container;
            _root = root;
            _release = Release;
        }

        public void Initialize()
        {
            _events.AddListener<OnGameConfigsLoadedGameEvent>(OnConfigsLoaded);
        }

        public void Dispose()
        {
            _events.RemoveListener<OnGameConfigsLoadedGameEvent>(OnConfigsLoaded);
        }

        public void Play(VfxId id, Vector3 position, string text = null)
        {
            Stack<VfxInstance> pool = _pools[id];
            VfxInstance instance = pool.Count > 0 ? pool.Pop() : Create(_entries[id]);
            _active.Add(instance);
            instance.Play(id, position, text, _release);
        }

        public void StopAll()
        {
            for (int index = _active.Count - 1; index >= 0; index--)
                Release(_active[index]);
        }

        private void Release(VfxInstance instance)
        {
            if (!_active.Remove(instance))
                return;

            instance.Stop();
            _pools[instance.Id].Push(instance);
        }

        private void OnConfigsLoaded(OnGameConfigsLoadedGameEvent message)
        {
            if (!message.IsSuccess)
                return;

            foreach (VfxEntry entry in _configsLoadingService.Configs.Vfx.Entries)
            {
                Stack<VfxInstance> pool = new Stack<VfxInstance>();
                _entries[entry.Id] = entry;
                _pools[entry.Id] = pool;

                for (int index = 0; index < entry.PrewarmCount; index++)
                    pool.Push(Create(entry));
            }
        }

        private VfxInstance Create(VfxEntry entry)
        {
            VfxInstance instance = _container.InstantiatePrefabForComponent<VfxInstance>(entry.Prefab, _root);
            instance.gameObject.SetActive(false);
            return instance;
        }
    }
}
