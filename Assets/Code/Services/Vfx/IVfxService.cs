using UnityEngine;

namespace SpaceDefence.Vfx
{
    public interface IVfxService
    {
        void Play(VfxId id, Vector3 position);

        void StopAll();
    }
}
