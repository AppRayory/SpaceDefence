using SpaceDefence.Vfx;
using UnityEngine;

namespace SpaceDefence.Tests
{
    public sealed class FakeVfxService : IVfxService
    {
        public void Play(VfxId id, Vector3 position, string text = null)
        {
        }

        public void StopAll()
        {
        }
    }
}
