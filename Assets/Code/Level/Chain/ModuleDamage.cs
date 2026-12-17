using UnityEngine;

namespace SpaceDefence.Chain
{
    public readonly struct ModuleDamage
    {
        public readonly int ModuleIndex;
        public readonly int Amount;
        public readonly Vector3 Direction;
        public readonly bool IsBlast;

        public ModuleDamage(int moduleIndex, int amount, Vector3 direction, bool isBlast)
        {
            ModuleIndex = moduleIndex;
            Amount = amount;
            Direction = direction;
            IsBlast = isBlast;
        }
    }
}
