using SpaceDefence.Chain;

namespace SpaceDefence.Projectiles
{
    public readonly struct ModuleHit
    {
        public readonly ModuleInstance Module;
        public readonly int SpawnVersion;
        public readonly float Fraction;

        public ModuleHit(ModuleInstance module, int spawnVersion, float fraction)
        {
            Module = module;
            SpawnVersion = spawnVersion;
            Fraction = fraction;
        }
    }
}
