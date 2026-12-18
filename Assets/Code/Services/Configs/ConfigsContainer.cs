namespace SpaceDefence.Configs
{
    public sealed class ConfigsContainer
    {
        public LevelConfig Level { get; set; }
        public ModulesConfig Modules { get; set; }
        public TurretConfig Turret { get; set; }
        public ProjectilesConfig Projectiles { get; set; }
        public VfxConfig Vfx { get; set; }
        public AudioConfig Audio { get; set; }
        public UpgradesConfig Upgrades { get; set; }
    }
}
