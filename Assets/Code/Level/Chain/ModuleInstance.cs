using System;
using SpaceDefence.Configs;
using SpaceDefence.Route;
using UnityEngine;

namespace SpaceDefence.Chain
{
    public sealed class ModuleInstance : MonoBehaviour
    {
        [SerializeField] private ModuleView _view;

        private Action<ModuleInstance> _returnToPool;

        public int Index { get; private set; }
        public ModuleSetup Setup { get; private set; }
        public int HitPoints { get; private set; }
        public int MaxHitPoints { get; private set; }
        public bool IsAlive { get; private set; }
        public int SpawnVersion { get; private set; }
        public Vector3 Position { get; private set; }
        public Vector3 PreviousPosition { get; private set; }
        public ModuleView View => _view;

        public void Activate(int index, ModuleSetup setup, int maxHitPoints, RoutePose pose, float turn, Action<ModuleInstance> returnToPool)
        {
            SpawnVersion++;
            Index = index;
            Setup = setup;
            MaxHitPoints = maxHitPoints;
            HitPoints = maxHitPoints;
            IsAlive = true;
            _returnToPool = returnToPool;

            gameObject.SetActive(true);
            _view.ResetView(index);
            SetPose(pose, turn);
            PreviousPosition = Position;
        }

        public void SetPose(RoutePose pose, float turn)
        {
            PreviousPosition = Position;
            Position = pose.Position;
            _view.SetPose(pose, turn);
        }

        public bool TakeDamage(int amount, Vector3 direction)
        {
            HitPoints = Mathf.Max(0, HitPoints - amount);
            _view.PlayHit(direction, HitPoints, MaxHitPoints);
            if (HitPoints > 0)
                return false;

            DestroyModule();
            return true;
        }

        public void DestroyModule()
        {
            HitPoints = 0;
            IsAlive = false;
            _view.PlayDestroy(Despawn);
        }

        public void Despawn()
        {
            if (_returnToPool == null)
                return;

            Action<ModuleInstance> returnToPool = _returnToPool;
            _returnToPool = null;
            IsAlive = false;
            gameObject.SetActive(false);
            returnToPool.Invoke(this);
        }
    }
}
