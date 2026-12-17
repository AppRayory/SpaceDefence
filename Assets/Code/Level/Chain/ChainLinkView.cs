using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace SpaceDefence.Chain
{
    public sealed class ChainLinkView : MonoBehaviour
    {
        [Tooltip("One link per pair of neighbour modules. The mesh is one meter long along Z.")]
        [SerializeField] private Transform[] _links = Array.Empty<Transform>();
        [SerializeField] private float _height = 0.5f;

        private IChainSpawnService _chain;

        [Inject]
        private void Construct(IChainSpawnService chain)
        {
            _chain = chain;
        }

        private void LateUpdate()
        {
            IReadOnlyList<ModuleInstance> modules = _chain.Modules;
            for (int index = 0; index < _links.Length; index++)
            {
                bool isVisible = index + 1 < modules.Count && modules[index].IsAlive && modules[index + 1].IsAlive;
                if (_links[index].gameObject.activeSelf != isVisible)
                    _links[index].gameObject.SetActive(isVisible);

                if (!isVisible)
                    continue;

                Vector3 from = modules[index + 1].Position + Vector3.up * _height;
                Vector3 to = modules[index].Position + Vector3.up * _height;
                _links[index].SetPositionAndRotation((from + to) * 0.5f, Quaternion.LookRotation(to - from, Vector3.up));
                _links[index].localScale = new Vector3(1f, 1f, Vector3.Distance(from, to));
            }
        }
    }
}
