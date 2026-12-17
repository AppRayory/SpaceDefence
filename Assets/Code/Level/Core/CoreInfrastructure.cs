using MoonChain.Chain;
using MoonChain.Outcome;
using MoonChain.PlayerInput;
using MoonChain.Projectiles;
using MoonChain.Turret;
using MoonChain.Updater;
using MoonChain.Vfx;

namespace MoonChain.Core
{
    public sealed class CoreInfrastructure : ICoreInfrastructure
    {
        private readonly IUpdaterService _updater;
        private readonly LevelInputService _input;
        private readonly ChainSpawnService _chain;
        private readonly TurretService _turret;
        private readonly ProjectileService _projectiles;
        private readonly LevelOutcomeService _outcome;
        private readonly IVfxService _vfx;

        public CoreInfrastructure(
            IUpdaterService updater,
            LevelInputService input,
            ChainSpawnService chain,
            TurretService turret,
            ProjectileService projectiles,
            LevelOutcomeService outcome,
            IVfxService vfx)
        {
            _updater = updater;
            _input = input;
            _chain = chain;
            _turret = turret;
            _projectiles = projectiles;
            _outcome = outcome;
            _vfx = vfx;
        }

        public void Initialize()
        {
            _chain.Initialize();
            _projectiles.Initialize();

            _updater.Register(_input);
            _updater.Register(_chain);
            _updater.Register(_turret);
            _updater.Register(_projectiles);
            _updater.Register(_outcome);
        }

        public void ResetLevel()
        {
            _projectiles.DespawnAll();
            _chain.DespawnAll();
            _vfx.StopAll();
            _turret.ResetFire();
            _outcome.ResetOutcome();
        }
    }
}
